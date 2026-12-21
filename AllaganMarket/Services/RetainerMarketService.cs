using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using AllaganMarket.Agents;
using AllaganMarket.Models;
using AllaganMarket.Services.Interfaces;

using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using Dalamud.Utility.Signatures;

using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;

using Microsoft.Extensions.Hosting;

using AgentRetainer = AllaganMarket.Agents.AgentRetainer;

namespace AllaganMarket.Services;

/// <summary>
/// Keeps track of market events by consuming data from various other services.
/// </summary>
public class RetainerMarketService(
    IGameInteropProvider gameInteropProvider,
    IPluginLog pluginLog,
    IInventoryService inventoryService,
    IAddonLifecycle addonLifecycle,
    IRetainerService retainerService,
    IFramework framework,
    IGameGui gameGui,
    IAtkOrderService atkOrderService) : IRetainerMarketService
{
    private readonly StableRead<SaleItem?> pending = new();
    private ulong retainerId;
    private long? waitingSince;
    private bool waitLogged;
    private bool initialLoadingDone;
    private long nextCheck;

    private Hook<AgentInterface.Delegates.ReceiveEvent>? onReceiveEventHook;

    public delegate void ItemEventDelegate(RetainerMarketListEvent listEvent);

    public delegate void MarketEventDelegate();

    public delegate void UpdatedEventDelegate(RetainerMarketListEventType listEvent);

    /// <summary>
    /// A item was added to your market listings for the active retainer
    /// </summary>
    public event ItemEventDelegate? OnItemAdded;

    /// <summary>
    /// A item was removed from your market listings for the active retainer
    /// </summary>
    public event ItemEventDelegate? OnItemRemoved;

    /// <summary>
    /// A item was updated on your market listings for the active retainer
    /// </summary>
    public event ItemEventDelegate? OnItemUpdated;

    /// <summary>
    /// Any event happened
    /// </summary>
    public event UpdatedEventDelegate? OnUpdated;

    /// <summary>
    /// The retainer window was opened
    /// </summary>
    public event MarketEventDelegate? OnOpened;

    /// <summary>
    /// The retainer window was closed
    /// </summary>
    public event MarketEventDelegate? OnClosed;

    public IGameInteropProvider GameInteropProvider { get; } = gameInteropProvider;

    public IPluginLog PluginLog { get; } = pluginLog;

    public IInventoryService InventoryService { get; } = inventoryService;

    public IAddonLifecycle AddonLifecycle { get; } = addonLifecycle;

    public IRetainerService RetainerService { get; } = retainerService;

    public IFramework Framework { get; } = framework;

    public IAtkOrderService AtkOrderService { get; } = atkOrderService;

    public bool InBadState { get; private set; }

    public SaleItem?[] SaleItems { get; private set; } = new SaleItem[20];

    public HashSet<short> ActiveSlots { get; } = [];

    private RetainerMarketListEvent? MarketListEvent { get; set; }

    public void Dispose()
    {
        this.onReceiveEventHook?.Dispose();
    }

    public unsafe Task StartAsync(CancellationToken cancellationToken)
    {
        this.GameInteropProvider.InitializeFromAttributes(this);
        this.AddonLifecycle.RegisterListener(AddonEvent.PostRefresh, "RetainerSellList", this.PostRefreshList);
        this.AddonLifecycle.RegisterListener(AddonEvent.PreReceiveEvent, "RetainerSell", this.RetainerSellReceiveEvent);
        this.onReceiveEventHook ??= this.GameInteropProvider.HookFromAddress<AgentInterface.Delegates.ReceiveEvent>(AgentModule.Instance()->GetAgentByInternalId(AgentId.Retainer)->VirtualTable->ReceiveEvent, this.RetainerItemCommandDetour);
        this.onReceiveEventHook?.Enable();
        this.Framework.Update += this.FrameworkOnUpdate;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        this.Framework.Update -= this.FrameworkOnUpdate;
        this.AddonLifecycle.UnregisterListener(AddonEvent.PostRefresh, "RetainerSellList", this.PostRefreshList);
        this.AddonLifecycle.UnregisterListener(
            AddonEvent.PreReceiveEvent,
            "RetainerSell",
            this.RetainerSellReceiveEvent);
        this.onReceiveEventHook?.Disable();
        return Task.CompletedTask;
    }

    private unsafe void RetainerSellReceiveEvent(AddonEvent type, AddonArgs args)
    {
        if (args is AddonReceiveEventArgs receiveEventArgs)
        {
            this.PluginLog.Verbose($"Event Param: {receiveEventArgs.EventParam}");
            this.PluginLog.Verbose($"Atk Event Param: {receiveEventArgs.AtkEventType}");
            var value = (AtkEventData*)receiveEventArgs.AtkEventData;
            this.PluginLog.Verbose(value->ListItemData.SelectedIndex.ToString());
        }
    }

    private unsafe AtkValue* RetainerItemCommandDetour(
        AgentInterface* thisPtr,
        AtkValue* returnValue,
        AtkValue* values,
        uint a4,
        ulong eventKind)
    {
        try
        {
            this.PluginLog.Verbose("Item added to market.");
            var currentOrder = this.AtkOrderService.GetCurrentOrder();
            if (this.RetainerService.RetainerId == 0 || !this.HasCurrentSnapshot())
            {
                this.InBadState = this.RetainerService.RetainerId != 0;
                return this.onReceiveEventHook!.Original(thisPtr, returnValue, values, a4, eventKind);
            }

            if (currentOrder == null)
            {
                this.PluginLog.Verbose("No market order is available, unable to parse.");
                return this.onReceiveEventHook!.Original(thisPtr, returnValue, values, a4, eventKind);
            }

            var selectedItemContainer = this.InventoryService.GetInventoryContainer(InventoryType.BlockedItems);
            if (selectedItemContainer == null || values == null || a4 == 0)
            {
                return this.onReceiveEventHook!.Original(thisPtr, returnValue, values, a4, eventKind);
            }

            var selectedItem = selectedItemContainer->GetInventorySlot(0);
            if (selectedItem == null)
            {
                return this.onReceiveEventHook!.Original(thisPtr, returnValue, values, a4, eventKind);
            }

            var agentRetainer = (AgentRetainer*)thisPtr;

            // Values is the event sub command, cancel save price, save price, update price
            var subCommand = values->Int;
            var onMarket = selectedItem->Container == InventoryType.RetainerMarket;
            var retainerMarketContainer = this.InventoryService.GetInventoryContainer(InventoryType.RetainerMarket);

            this.ActiveSlots.Clear();

            for (short i = 0; i < retainerMarketContainer->Size; i++)
            {
                if (retainerMarketContainer->Items[i].ItemId != 0)
                {
                    this.ActiveSlots.Add(i);
                }
            }

            var eventType = RetainerMarketListEventType.Unknown;
            var price = agentRetainer->CurrentPrice;
            var hasEvent = false;
            var isHq = selectedItem->Flags.HasFlag(InventoryItem.ItemFlags.HighQuality);
            var slot = selectedItem->Slot;
            if (a4 == 5 && eventKind == 5 && subCommand == 0)
            {
                this.PluginLog.Verbose("Item removed from market.");
                eventType = RetainerMarketListEventType.Removed;
                hasEvent = true;
            }
            else
            {
                if (a4 == 1 && eventKind == 8 && subCommand == 0)
                {
                    if (onMarket)
                    {
                        this.PluginLog.Verbose("Item updated on market.");
                        eventType = RetainerMarketListEventType.Updated;
                        hasEvent = true;
                    }
                    else
                    {
                        this.PluginLog.Verbose("Item added to market.");
                        eventType = RetainerMarketListEventType.Added;
                        var nextFreeSlot = this.InventoryService.GetNextFreeSlot(InventoryType.RetainerMarket);
                        if (nextFreeSlot == null)
                        {
                            this.PluginLog.Error(
                                "A market item was added, but there was no slot free, this is definitely a bug.");
                        }
                        else
                        {
                            slot = nextFreeSlot.Value;
                            hasEvent = true;
                        }
                    }
                }
            }

            // Store the original quantity of the stack in the inventory, then compare it with the new value once the retainer item command has finished to work out how much they put up
            var originalQuantity = selectedItem->Quantity;

            if (hasEvent && slot >= 0 && slot < MarketSnapshot.Capacity)
            {
                this.MarketListEvent = new RetainerMarketListEvent(eventType, slot);
                if (eventType != RetainerMarketListEventType.Removed)
                {
                    var saleItem = new SaleItem(
                        *selectedItem,
                        price,
                        this.RetainerService.RetainerId,
                        this.RetainerService.RetainerWorldId,
                        currentOrder.TryGetValue(slot, out var menuIndex) ? (uint)menuIndex : 999);
                    this.MarketListEvent.SaleItem = saleItem;
                }
            }

            var retainerItemCommandDetour = this.onReceiveEventHook!.Original(thisPtr, returnValue, values, a4, eventKind);

            if (eventType == RetainerMarketListEventType.Added && this.MarketListEvent?.SaleItem != null)
            {
                this.MarketListEvent.SaleItem.Quantity = (uint)(originalQuantity - selectedItem->Quantity);
            }

            return retainerItemCommandDetour;
        }
        catch (Exception e)
        {
            this.PluginLog.Error(e.Message);
        }

        return this.onReceiveEventHook!.Original(thisPtr, returnValue, values, a4, eventKind);
    }

    private unsafe void PostRefreshList(AddonEvent type, AddonArgs args)
    {
        if (!this.HasCurrentSnapshot())
        {
            this.MarketListEvent = null;
            this.InBadState = true;
            return;
        }

        var retainerMarketContainer = this.InventoryService.GetInventoryContainer(InventoryType.RetainerMarket);

        if (this.MarketListEvent != null)
        {
            if (this.MarketListEvent.EventType == RetainerMarketListEventType.Removed)
            {
                var slotFound = false;
                for (short i = 0; i < retainerMarketContainer->Size; i++)
                {
                    if (retainerMarketContainer->Items[i].ItemId == 0 && this.ActiveSlots.Contains(i))
                    {
                        this.MarketListEvent.Slot = i;
                        slotFound = true;
                        break;
                    }
                }

                if (!slotFound)
                {
                    this.PluginLog.Error("Removed an item from the market, but could not determine which slot.");
                    return;
                }
            }

            this.PluginLog.Debug("Market list event detected: " + this.MarketListEvent.AsDebugString());
            if (this.MarketListEvent.SaleItem == null)
            {
                this.SaleItems[this.MarketListEvent.Slot] = null;
            }
            else
            {
                this.SaleItems[this.MarketListEvent.Slot] = this.MarketListEvent.SaleItem;
            }

            var currentOrder = this.AtkOrderService.GetCurrentOrder();
            if (currentOrder != null)
            {
                this.PluginLog.Verbose($"Current order has {currentOrder.Count} items");
                foreach (var item in currentOrder)
                {
                    this.PluginLog.Verbose($"Item {item.Key}: {item.Value}");
                }

                for (var index = 0; index < this.SaleItems.Length; index++)
                {
                    var item = this.SaleItems[index];
                    if (item != null && currentOrder.ContainsKey(index))
                    {
                        item.MenuIndex = (uint)currentOrder[index];
                    }
                }
            }

            switch (this.MarketListEvent.EventType)
            {
                case RetainerMarketListEventType.Added:
                    this.OnItemAdded?.Invoke(this.MarketListEvent);
                    break;
                case RetainerMarketListEventType.Removed:
                    this.OnItemRemoved?.Invoke(this.MarketListEvent);
                    break;
                case RetainerMarketListEventType.Updated:
                    this.OnItemUpdated?.Invoke(this.MarketListEvent);
                    break;
            }

            var completed = this.MarketListEvent.EventType;
            this.MarketListEvent = null;
            this.OnUpdated?.Invoke(completed);
        }
    }

    private bool HasCurrentSnapshot()
    {
        return !this.InBadState && this.retainerId != 0 && this.retainerId == this.RetainerService.RetainerId &&
               this.InventoryService.IsMarketReady(this.retainerId);
    }

    private bool WaitForSnapshot(string reason)
    {
        this.pending.Reset();
        this.waitingSince ??= Environment.TickCount64;
        if (!this.waitLogged && Environment.TickCount64 - this.waitingSince >= 5000)
        {
            this.waitLogged = true;
            this.PluginLog.Warning($"[CN] 雇员出售列表同步超时，仍在重试：{reason}");
        }

        return false;
    }

    private unsafe bool TryLoadItems(ulong id, Dictionary<int, int>? order)
    {
        if (this.RetainerService.RetainerWorldId == 0 || !this.InventoryService.IsMarketReady(id))
        {
            return this.WaitForSnapshot("雇员身份或库存容器未就绪");
        }

        var manager = InventoryManager.Instance();
        var retainer = RetainerManager.Instance()->GetActiveRetainer();
        var market = this.InventoryService.GetInventoryContainer(InventoryType.RetainerMarket);
        if (manager == null || retainer == null || market == null || market->Items == null ||
            !market->IsLoaded || market->Size != MarketSnapshot.Capacity)
        {
            return this.WaitForSnapshot("出售栏位数量或状态异常");
        }

        uint occupied = 0, priced = 0, listed = 0;
        var items = new SaleItem?[MarketSnapshot.Capacity];
        for (short i = 0; i < items.Length; i++)
        {
            if (order != null && order.ContainsKey(i))
            {
                listed |= 1u << i;
            }

            var item = market->Items[i];
            if (item.ItemId == 0)
            {
                continue;
            }

            occupied |= 1u << i;
            var price = manager->GetRetainerMarketPrice(i);
            if (item.Quantity <= 0 || item.Slot != i)
            {
                return this.WaitForSnapshot("物品数量或栏位未就绪");
            }

            if (price > 0)
            {
                priced |= 1u << i;
            }

            var position = order == null ? 1000u : order.TryGetValue(i, out var index) ? (uint)index : 999u;
            items[i] = new SaleItem(item, price, id, this.RetainerService.RetainerWorldId, position);
        }

        if (!MarketSnapshot.IsComplete(
                id,
                retainer->RetainerId,
                retainer->MarketItemCount,
                occupied,
                priced,
                order == null ? null : listed))
        {
            return this.WaitForSnapshot("库存与价格、出售列表或雇员摘要不一致");
        }

        if (!this.pending.Confirm(id, this.RetainerService.RetainerGil, items))
        {
            return false;
        }

        this.waitingSince = null;
        this.waitLogged = false;
        this.SaleItems = items;
        return true;
    }

    private void FrameworkOnUpdate(IFramework framework)
    {
        var id = this.RetainerService.RetainerId;
        if (this.retainerId != id)
        {
            var wasOpen = this.retainerId != 0;
            this.retainerId = id;
            this.initialLoadingDone = false;
            this.InBadState = id != 0;
            this.MarketListEvent = null;
            this.ActiveSlots.Clear();
            this.SaleItems = new SaleItem?[MarketSnapshot.Capacity];
            this.pending.Reset();
            this.waitingSince = null;
            this.waitLogged = false;
            this.nextCheck = 0;
            if (wasOpen)
            {
                // Publishing an empty inventory here would falsely reconcile the next retainer.
                this.OnClosed?.Invoke();
            }
        }

        if (id == 0 || Environment.TickCount64 < this.nextCheck)
        {
            return;
        }

        this.nextCheck = Environment.TickCount64 + 100;
        var sellList = gameGui.GetAddonByName("RetainerSellList");
        var selling = sellList != IntPtr.Zero && sellList.IsVisible;
        if (!selling)
        {
            this.initialLoadingDone = false;
            var menu = gameGui.GetAddonByName("SelectString");
            if (!this.InBadState || menu == IntPtr.Zero || !menu.IsVisible)
            {
                this.pending.Reset();
                return;
            }
        }
        else if (this.initialLoadingDone && !this.InBadState)
        {
            return;
        }

        var order = selling ? this.AtkOrderService.GetCurrentOrder() : null;
        if (selling && order == null)
        {
            this.WaitForSnapshot("出售列表尚未就绪");
            this.InBadState = true;
            return;
        }

        if (!this.TryLoadItems(id, order))
        {
            this.InBadState = true;
            return;
        }

        this.InBadState = false;
        this.initialLoadingDone = selling;
        this.OnOpened?.Invoke();
        this.OnUpdated?.Invoke(RetainerMarketListEventType.Initial);
    }
}

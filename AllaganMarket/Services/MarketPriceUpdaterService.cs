using System;
using System.Threading;
using System.Threading.Tasks;

using AllaganMarket.GameInterop;

using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using Dalamud.Utility.Signatures;

using Microsoft.Extensions.Hosting;

namespace AllaganMarket.Services;

/// <summary>
/// Reports market board requests for the undercut service.
/// </summary>
public class MarketPriceUpdaterService(IGameInteropProvider gameInteropProvider, IPluginLog pluginLog)
    : IHostedService, IDisposable
{
    [Signature(
        "48 89 5C 24 ?? 57 48 83 EC 20 48 8B 0D ?? ?? ?? ?? 48 8B DA E8 ?? ?? ?? ??",
        DetourName = nameof(ItemRequestStartPacketDetour))]
    private readonly Hook<MarketBoardItemRequestStartPacketHandler>? itemRequestStartPacketDetourHook = null;
    private uint currentSequenceId;

    public delegate void MarketBoardItemRequestReceivedDelegate(MarketBoardItemRequest request);

    private delegate void MarketBoardItemRequestStartPacketHandler(uint a1, nint packetRef);

    public event MarketBoardItemRequestReceivedDelegate? MarketBoardItemRequestReceived;

    public IGameInteropProvider GameInteropProvider { get; } = gameInteropProvider;

    public IPluginLog PluginLog { get; } = pluginLog;

    public uint CurrentSequenceId => this.currentSequenceId;

    public void Dispose()
    {
        this.itemRequestStartPacketDetourHook?.Dispose();
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        this.GameInteropProvider.InitializeFromAttributes(this);
        this.itemRequestStartPacketDetourHook?.Enable();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        this.itemRequestStartPacketDetourHook?.Disable();
        return Task.CompletedTask;
    }

    private void ItemRequestStartPacketDetour(uint a1, nint packetRef)
    {
        try
        {
            this.MarketBoardItemRequestReceived?.Invoke(MarketBoardItemRequest.Read(packetRef));
        }
        catch (Exception ex)
        {
            this.PluginLog.Error(ex, "ItemRequestStartPacketDetour threw an exception");
        }

        this.itemRequestStartPacketDetourHook!.OriginalDisposeSafe(a1, packetRef);
    }
}

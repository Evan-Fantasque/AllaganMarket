using System.Threading;
using System.Threading.Tasks;

using AllaganMarket.Services.Interfaces;

using FFXIVClientStructs.FFXIV.Client.Game;

namespace AllaganMarket.Services;

public class InventoryService : IInventoryService
{
    public unsafe bool IsMarketReady(ulong retainerId)
    {
        var manager = InventoryManager.Instance();
        var retainers = RetainerManager.Instance();
        if (manager == null || retainers == null || !retainers->IsReady || retainerId == 0)
        {
            return false;
        }

        var active = retainers->GetActiveRetainer();
        var container = manager->GetInventoryContainer(InventoryType.RetainerMarket);
        return active != null && active->RetainerId == retainerId &&
               container != null && container->IsLoaded && container->Items != null &&
               container->Size == MarketSnapshot.Capacity;
    }

    public unsafe short? GetNextFreeSlot(InventoryType inventoryType)
    {
        var container = InventoryManager.Instance()->GetInventoryContainer(inventoryType);
        if (container != null && container->IsLoaded && container->Items != null)
        {
            for (short i = 0; i < container->Size; i++)
            {
                if (container->Items[i].ItemId == 0)
                {
                    return i;
                }
            }
        }

        return null;
    }

    public unsafe InventoryContainer* GetInventoryContainer(InventoryType inventoryType)
    {
        return InventoryManager.Instance()->GetInventoryContainer(inventoryType);
    }

    public unsafe InventoryItem* GetInventorySlot(InventoryType inventoryType, int index)
    {
        return InventoryManager.Instance()->GetInventorySlot(inventoryType, index);
    }

    public unsafe int GetInventoryItemCount(
        uint itemId,
        bool isHq = false,
        bool checkEquipped = true,
        bool checkArmory = true,
        short minCollectability = 0)
    {
        return InventoryManager.Instance()->GetInventoryItemCount(
            itemId,
            isHq,
            checkEquipped,
            checkArmory,
            minCollectability);
    }

    public unsafe int GetItemCountInContainer(
        uint itemId,
        InventoryType inventoryType,
        bool isHq = false,
        short minCollectability = 0)
    {
        return InventoryManager.Instance()->GetItemCountInContainer(itemId, inventoryType, isHq, minCollectability);
    }

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

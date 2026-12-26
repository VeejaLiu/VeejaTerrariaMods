using System;
using Terraria;
using Terraria.ModLoader;
using VeejaRobotAssistant.Common;

namespace VeejaRobotAssistant;

// Shared click rules for multiplayer windows. Single player still uses ItemSlot.Handle.
internal static class RobotUiSlots
{
    internal static bool Same(Item left, Item right) =>
        !left.IsAir && !right.IsAir && left.type == right.type && left.prefix == right.prefix &&
        ItemLoader.CanStack(left, right);

    internal static void Left(ref Item slot, ref Item held, Func<Item, bool> accepts)
    {
        if (!held.IsAir && !accepts(held))
            return;
        if (held.IsAir)
        {
            if (slot.IsAir)
                return;
            held = slot;
            slot = new Item();
            return;
        }
        if (slot.IsAir)
        {
            slot = held;
            held = new Item();
            return;
        }
        if (Same(slot, held) && slot.stack < slot.maxStack)
        {
            ItemLoader.TryStackItems(slot, held, out _);
            if (held.stack <= 0)
                held.TurnToAir();
            return;
        }
        (slot, held) = (held, slot);
    }

    internal static void Right(ref Item slot, ref Item held, Func<Item, bool> accepts)
    {
        if (held.IsAir)
        {
            if (slot.IsAir)
                return;
            if (slot.stack <= 1)
            {
                held = slot;
                slot = new Item();
                return;
            }
            held = ItemLoader.TransferWithLimit(slot, 1);
            return;
        }
        if (!accepts(held))
            return;
        if (slot.IsAir)
            slot = ItemLoader.TransferWithLimit(held, 1);
        else if (Same(slot, held) && slot.stack < slot.maxStack)
            ItemLoader.StackItems(slot, held, out _, numToTransfer: 1);
        if (held.stack <= 0)
            held.TurnToAir();
    }

    // Deposit only into the inventory we can actually synchronize with the owner.
    internal static Item Withdraw(Player player, Item item)
    {
        Span<int> before = stackalloc int[50];
        for (int i = 0; i < before.Length; i++)
            before[i] = player.inventory[i].IsAir ? 0 : player.inventory[i].stack;
        InventoryTransfer.Store(player.inventory.AsSpan(0, 50), item);
        if (Main.netMode == Terraria.ID.NetmodeID.Server)
            for (int i = 0; i < before.Length; i++)
                if (before[i] != player.inventory[i].stack)
                    Network.SyncSlot(player, i);
        return item.stack <= 0 ? new Item() : item;
    }
}

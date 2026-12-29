using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using VeejaRobotAssistant.Common;
using VeejaRobotAssistant.Content.Robots.Combat;
using VeejaRobotAssistant.Content.Robots.Fishing;
using VeejaRobotAssistant.Content.Robots.Mining;
using VeejaRobotAssistant.Content.Robots.Shared;
using VeejaRobotAssistant.Content.Robots.Woodland;

namespace VeejaRobotAssistant;

internal static partial class RobotUi
{
    private static void Apply(Player player, Session session, UiAction action, BinaryReader reader)
    {
        switch (action)
        {
            case UiAction.SetTree when session.Robot is WoodlandSentinelRobot woodland:
                WoodKind kind = (WoodKind)reader.ReadByte();
                byte value = reader.ReadByte();
                if (value <= 1) woodland.SetTree(kind, value == 1);
                break;
            case UiAction.Click:
                ClickServer(player, session, (UiStore)reader.ReadByte(), reader.ReadUInt16(), (UiClick)reader.ReadByte());
                break;
            case UiAction.ShiftDeposit:
                DepositServer(player, session, reader.ReadByte(), reader.ReadBoolean());
                break;
            case UiAction.Inventory:
                InventoryServer(player, session, reader.ReadByte(), (UiClick)reader.ReadByte());
                break;
            case UiAction.WithdrawAll:
                bool tackle = reader.ReadBoolean();
                if (session.Robot is FishingSentinelRobot fish && session.Held.IsAir)
                {
                    Item[] slots = tackle ? fish.Tackle.Slots : fish.InventoryItems;
                    for (int i = 0; i < slots.Length; i++)
                        if (!slots[i].IsAir) slots[i] = RobotUiSlots.Withdraw(player, slots[i]);
                    fish.NPC.netUpdate = true;
                }
                break;
            case UiAction.CombatSet when session.Robot is CombatSentinel combat:
                CombatSetServer(player, combat, reader.ReadByte(), reader.ReadByte());
                break;
            case UiAction.CombatUpgrade when session.Robot is CombatSentinel chassis:
                if (reader.ReadByte() == chassis.Kit.Tier) chassis.Upgrade(player);
                break;
            case UiAction.CombatCargo when session.Robot is CombatSentinel carrier:
                if (reader.ReadByte() == carrier.Kit.CargoLevel) carrier.UpgradeCargo(player);
                break;
            case UiAction.Mine when session.Kind == UiKind.Mine:
                MineServer(player, session, reader);
                break;
        }
    }

    private static void ClickServer(Player player, Session session, UiStore store, int slot, UiClick click)
    {
        if (!Enum.IsDefined(click)) return;
        Item[] slots;
        Func<Item, bool> accepts;
        switch (store)
        {
            case UiStore.Supplies when session.Kind == UiKind.Mine:
                var station = MiningStation.Current;
                int row = slot / MiningStation.SupplyColumns;
                if ((uint)row >= station.Supplies.Length) return;
                slots = station.Supplies[row];
                slot %= MiningStation.SupplyColumns;
                accepts = item => MiningStation.SupplyRow(item) == row;
                break;
            case UiStore.Tackle when session.Robot is FishingSentinelRobot fish:
                slots = fish.Tackle.Slots;
                accepts = item => FishingTackle.Accepts(slot, item);
                break;
            case UiStore.Cargo when session.Robot is IStorageRobot worker:
                slots = worker.InventoryItems;
                accepts = item => worker is not FishingSentinelRobot || item.fishingPole <= 0 && item.bait <= 0;
                break;
            case UiStore.Combat when session.Robot is CombatSentinel combat:
                if (!combat.Kit.IsUnlocked(slot)) return;
                slots = combat.Kit.Items;
                accepts = item => combat.Kit.Accepts(slot, item);
                break;
            default: return;
        }
        if ((uint)slot >= slots.Length) return;
        if (click == UiClick.Shift)
        {
            if (!session.Held.IsAir || slots[slot].IsAir) return;
            slots[slot] = RobotUiSlots.Withdraw(player, slots[slot]);
        }
        else if (click == UiClick.Right)
            RobotUiSlots.Right(ref slots[slot], ref session.Held, accepts);
        else
            RobotUiSlots.Left(ref slots[slot], ref session.Held, accepts);

        if (store == UiStore.Cargo && !slots[slot].IsAir)
            RobotCoins.Compress(slots, slots[slot].type);
        if (session.Robot is CombatSentinel sentinel)
        {
            if (slot >= CombatLoadout.BackpackStart && !slots[slot].IsAir)
                sentinel.Kit.CompressCoins(slots[slot].type);
            sentinel.ClampVitals();
        }
        if (session.Robot != null) session.Robot.NPC.netUpdate = true;
    }

    private static void DepositServer(Player player, Session session, int playerSlot, bool mineUpgrades)
    {
        if ((uint)playerSlot >= 50 || !session.Held.IsAir) return;
        ref Item item = ref player.inventory[playerSlot];
        if (item.IsAir || item.favorited) return;
        if (session.Robot is IStorageRobot worker)
        {
            if (worker is FishingSentinelRobot fish && (item.fishingPole > 0 || item.bait > 0))
                fish.Tackle.Deposit(item);
            else
                InventoryTransfer.StoreCargo(worker.InventoryItems, item);
            if (item.stack <= 0) item.TurnToAir();
        }
        else if (session.Robot is CombatSentinel combat)
            combat.Kit.Deposit(ref item);
        else if (session.Kind == UiKind.Mine)
        {
            var station = MiningStation.Current;
            if (mineUpgrades)
            {
                if (station.Pickaxe.IsAir && item.pick > 0 && item.axe == 0 && item.hammer == 0 && item.stack == 1)
                    station.ExchangePickaxe(ref item);
            }
            else
                station.DepositSupply(item);
        }
        Network.SyncSlot(player, playerSlot);
        if (session.Robot != null) session.Robot.NPC.netUpdate = true;
    }

    private static void InventoryServer(Player player, Session session, int slot, UiClick click)
    {
        if ((uint)slot >= 50 || click is not (UiClick.Left or UiClick.Right)) return;
        ref Item inv = ref player.inventory[slot];
        if (click == UiClick.Right)
            RobotUiSlots.Right(ref inv, ref session.Held, _ => true);
        else
            RobotUiSlots.Left(ref inv, ref session.Held, _ => true);
        Network.SyncSlot(player, slot);
    }

    private static void CombatSetServer(Player player, CombatSentinel combat, byte field, byte value)
    {
        switch (field)
        {
            case 0 when Enum.IsDefined((CombatMode)value):
                combat.Kit.Mode = (CombatMode)value;
                combat.FollowName = player.name;
                combat.Reanchor();
                break;
            case 1 when Enum.IsDefined((TargetPriority)value):
                combat.Kit.Priority = (TargetPriority)value;
                break;
            case 2:
                combat.Kit.PatrolTiles = Math.Clamp((int)value, 6, 40);
                break;
            case 3:
                combat.Kit.AutoLoot = value != 0;
                break;
            case 4:
                combat.Reanchor();
                break;
        }
        combat.NPC.netUpdate = true;
    }

    private static void MineServer(Player player, Session session, BinaryReader reader)
    {
        MineAction action = (MineAction)reader.ReadByte();
        int a = reader.ReadInt32(), b = reader.ReadInt32(), c = reader.ReadInt32(), d = reader.ReadInt32();
        var station = MiningStation.Current;
        // Two players may both press Start before either receives a fresh snapshot.
        bool started = station.Running || station.AwaitingMiner;
        if ((action == MineAction.Start && started) || (action == MineAction.Stop && !started)) return;
        if (action is MineAction.Resize or MineAction.Confirm or MineAction.Start)
        {
            if (!WorldGen.InWorld(a, b, 10) || c < 10 || c > MiningStation.MaxDepth(new Point(a, b)) ||
                d is < 5 or > 500) return;
        }
        var layout = new MiningStation.Layout(new Point(a, b), c, d);
        switch (action)
        {
            case MineAction.Confirm: station.ConfirmMouth(layout); break;
            case MineAction.Resize: station.ResizeSelected(layout); break;
            case MineAction.Start:
            case MineAction.Stop: station.ToggleWork(layout); break;
            case MineAction.Upgrade when Enum.IsDefined((MiningStation.Part)a):
                if (station.Level((MiningStation.Part)a) == b) station.Upgrade((MiningStation.Part)a, player);
                break;
            case MineAction.Import: station.ImportSupplies(); break;
            case MineAction.Retry: session.RetryResult = station.RetryObstacles(a != 0); break;
            case MineAction.Pack: station.PackComputer(player); break;
            case MineAction.Pick:
                Item incoming = session.Held;
                if (station.ExchangePickaxe(ref incoming))
                    session.Held = incoming;
                break;
        }
    }
}

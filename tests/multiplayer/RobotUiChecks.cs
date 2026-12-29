// Linked only into the disposable server package by tests/mining/run.py.
using System;
using System.IO;
using System.Reflection;
using Terraria.Net.Sockets;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using VeejaRobotAssistant.Content.Robots.Combat;
using VeejaRobotAssistant.Content.Robots.Fishing;
using VeejaRobotAssistant.Content.Robots.Mining;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant;

internal static partial class RobotUi
{
    private static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    public class TestSocket : DispatchProxy
    {
        internal int Sent;
        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            if (method?.Name == "AsyncSend") Sent++;
            return method?.ReturnType == typeof(bool) ? false : null;
        }
    }

    internal static void CheckMultiplayer()
    {
        var p = new Player { whoAmI = 0, active = true };
        var station = MiningStation.Current;
        var original = Main.npc[0];
        var clients = Netplay.Clients.ToArray();
        var socket = DispatchProxy.Create<ISocket, TestSocket>();
        for (int i = 0; i < clients.Length; i++)
            Netplay.Clients[i] = new RemoteClient { Id = i, Socket = socket };
        try
        {
            Main.npc[0] = new NPC { active = true };
            var console = new Session(10, UiKind.Mine, -1, null, Point.Zero);
            station.Supplies[0][0] = new Item(ItemID.Torch, 7);
            ClickServer(p, console, UiStore.Supplies, 0, UiClick.Right);
            Check(console.Held.stack == 1 && station.Supplies[0][0].stack == 6, "split supply");
            ClickServer(p, console, UiStore.Supplies, MiningStation.SupplyColumns, UiClick.Left);
            Check(console.Held.stack == 1 && station.Supplies[1][0].IsAir, "wrong row");
            ClickServer(p, console, UiStore.Supplies, ushort.MaxValue, UiClick.Left);
            ClickServer(p, console, UiStore.Supplies, 0, UiClick.Right);
            Check(console.Held.IsAir && station.Supplies[0][0].stack == 7, "right merge");
            ClickServer(p, console, UiStore.Supplies, 0, UiClick.Left);
            var other = new Session(11, UiKind.Mine, -1, null, Point.Zero);
            ClickServer(p, other, UiStore.Supplies, 0, UiClick.Left);
            Check(other.Held.IsAir && console.Held.stack == 7 && station.Supplies[0][0].IsAir, "two viewers");
            for (int i = 0; i < 50; i++) p.inventory[i] = new Item(ItemID.StoneBlock, 5);
            p.inventory[40] = new Item(ItemID.Torch);
            p.inventory[40].stack = p.inventory[40].maxStack - 2;
            Item left = RobotUiSlots.Withdraw(p, console.Held);
            Check(left.stack == 5 && p.inventory[40].stack == p.inventory[40].maxStack, "overflow");
            p.inventory[7].TurnToAir();
            Check(RobotUiSlots.Withdraw(p, left).IsAir && p.inventory[7].stack == 5, "return held");
            p.inventory[43] = new Item(ItemID.IronBar, 10);
            p.inventory[0] = new Item(ItemID.IronBar, 50) { favorited = true };
            Item stored = new(ItemID.LeadBar, 4);
            Check(!MiningStation.SpendBars(p, 1, [stored]) && p.inventory[43].stack == 10 &&
                stored.stack == 4, "insufficient bars");
            stored.stack = 8;
            Check(MiningStation.SpendBars(p, 1, [stored]) && p.inventory[43].IsAir &&
                p.inventory[0].stack == 50 && stored.stack == 3, "player first, then chest");

            var npc = Main.npc[0];
            npc.SetDefaults(ModContent.NPCType<CombatSentinel>());
            npc.whoAmI = 0;
            npc.active = true;
            npc.Center = p.Center;
            Session? session = ForRobot(p, 7, 0, UiKind.Combat);
            Check(session != null && ForRobot(p, 7, 0, UiKind.Worker) == null, "target type");
            p.position.X += 500;
            Check(!Valid(p, session!), "range");
            p.position.X -= 500;
            p.dead = true;
            Check(!Valid(p, session!), "death");
            p.dead = false;
            session!.LastSeen = unchecked(Main.GameUpdateCount - 301UL);
            Check(!Valid(p, session), "timeout");
            session.LastSeen = Main.GameUpdateCount;
            Main.npc[0] = new NPC { active = true };
            Check(!Valid(p, session), "NPC index reuse");
            Main.npc[0] = npc;
            CheckRequests(p, npc);
            Check(((TestSocket)socket).Sent > 0, "inventory sync");
            CheckSnapshots();
            void Mine(Session viewer, MineAction action)
            {
                using var data = new MemoryStream();
                using var writer = new BinaryWriter(data);
                writer.Write((byte)action);
                writer.Write(100);
                writer.Write(400);
                writer.Write(30);
                writer.Write(20);
                data.Position = 0;
                MineServer(p, viewer, new BinaryReader(data));
                Check(data.Position == data.Length, "consumed mine request");
            }
            station.Running = true;
            Mine(other, MineAction.Start);
            Check(station.Running, "late start keeps mine running");
            Mine(console, MineAction.Stop);
            Mine(other, MineAction.Stop);
            Check(!station.Running && !station.AwaitingMiner, "duplicate stop");
            CheckFishing();
            CheckWorkers();
            global::VeejaRobotAssistant.Content.Robots.Woodland.WoodlandSentinelRobot.CheckAutomation();
            Console.WriteLine("checked multiplayer transfers, sessions, fleet sync and upgrade payment");
        }
        finally
        {
            clients.CopyTo(Netplay.Clients, 0);
            Main.npc[0] = original;
            station.ClearWorld();
        }
    }

    private static void CheckFishing()
    {
        static FishingSentinelRobot Create()
        {
            var npc = new NPC();
            npc.SetDefaults(ModContent.NPCType<FishingSentinelRobot>());
            return (FishingSentinelRobot)npc.ModNPC;
        }
        var server = Create();
        var client = Create();
        var slots = server.Tackle.Slots;
        slots[0] = new Item(ItemID.WoodFishingPole);
        slots[4] = new Item(ItemID.Worm, 7);
        slots[5] = new Item(ItemID.MasterBait, 2);
        void Sync()
        {
            using var data = new MemoryStream();
            server.SendExtraAI(new BinaryWriter(data));
            data.Position = 0;
            client.ReceiveExtraAI(new BinaryReader(data));
            Check(data.Position == data.Length && slots.Zip(client.Tackle.Slots).All(pair =>
                pair.First.type == pair.Second.type && pair.First.stack == pair.Second.stack), "sparse tackle sync");
        }
        Sync();
        slots[4].TurnToAir();
        Sync();
        Check(client.Bait?.type == ItemID.MasterBait, "next active bait");
    }

    private static void CheckRequests(Player player, NPC npc)
    {
        void Request(UiAction action, Action<BinaryWriter>? payload = null, uint id = 18)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)action);
            writer.Write(id);
            payload?.Invoke(writer);
            bytes.Position = 0;
            using var reader = new BinaryReader(bytes);
            ReceiveServer(player, reader);
            Check(bytes.Position == bytes.Length, "request consumption " + action);
        }
        void Target(BinaryWriter w) { w.Write(0); w.Write((byte)UiKind.Combat); }
        void Take(BinaryWriter w) { w.Write((byte)UiStore.Combat); w.Write((ushort)CombatLoadout.BackpackStart); w.Write((byte)UiClick.Left); }

        var combat = (CombatSentinel)npc.ModNPC;
        var bag = combat.Kit.Items;
        bag[CombatLoadout.BackpackStart] = new Item(ItemID.Wood, 9);
        for (int i = 0; i < 50; i++) player.inventory[i].TurnToAir();
        player.inventory[3] = new Item(ItemID.Wood, 2);
        Request(UiAction.OpenNpc, Target);
        Check(IsOpen(0) && sessions[0]!.Held.IsAir && player.inventory[3].stack == 2, "open takes nothing");
        Request(UiAction.Click, Take, 17);
        Check(bag[CombatLoadout.BackpackStart].stack == 9, "stale session");
        Request(UiAction.Click, Take);
        Check(sessions[0]!.Held.stack == 9 && bag[CombatLoadout.BackpackStart].IsAir, "server cursor");
        Request(UiAction.Close);
        Request(UiAction.Close);
        Check(!IsOpen(0) && player.inventory[3].stack == 11, "close returns once");
        Request(UiAction.OpenNpc, Target);
        player.position.X += 500;
        Request(UiAction.ShiftDeposit, w => { w.Write((byte)3); w.Write(false); });
        Check(!IsOpen(0) && player.inventory[3].stack == 11, "distant deposit rejected and closed");
        player.position.X -= 500;
        // Disconnect cannot deliver a slot update to the departed character.
        int Drops() => Main.item.Where(i => i is { active: true, type: ItemID.Wood }).Sum(i => i.stack);
        int before = Drops();
        bag[CombatLoadout.BackpackStart] = new Item(ItemID.Wood, 4);
        Request(UiAction.OpenNpc, Target);
        Request(UiAction.Click, Take);
        End(player, disconnected: true);
        End(player, disconnected: true);
        Check(!IsOpen(0) && Drops() == before + 4 && player.inventory[3].stack == 11, "disconnect drops once");
        var viewer = new Player { whoAmI = 1, active = true, Center = npc.Center };
        sessions[1] = ForRobot(viewer, 99, 0, UiKind.Combat);
        bag[CombatLoadout.BackpackStart] = new Item(ItemID.Wood, 6);
        ClickServer(viewer, sessions[1]!, UiStore.Combat, CombatLoadout.BackpackStart, UiClick.Left);
        Request(UiAction.OpenNpc, Target);
        Request(UiAction.Click, Take);
        Check(sessions[0]!.Held.IsAir && sessions[1]!.Held.stack == 6, "one combat withdrawal");
        Request(UiAction.Recall, Target);
        TickServer(viewer);
        TickServer(viewer);
        Check(sessions[1] == null && viewer.inventory.Where(i => i.type == ItemID.Wood).Sum(i => i.stack) == 6 &&
            !bag.Any(i => i.type == ItemID.Wood), "held combat cargo returned once on another player's recall");
        Check(!npc.active && player.inventory[0].ModItem is CombatFolded, "direct combat recall");
        player.inventory[0].TurnToAir();
        var station = MiningStation.Current;
        npc.SetDefaults(ModContent.NPCType<MiningTerminal>());
        npc.active = true;
        npc.Center = player.Center;
        var miner = new Miner { Cargo = MiningStation.Empty(20) };
        ((MiningTerminal)npc.ModNPC).Unit = miner;
        station.Fleet.Add(miner);
        Request(UiAction.Recall, w => { w.Write(0); w.Write((byte)UiKind.Mine); });
        Check(station.Fleet.Count == 0 && player.inventory[0].ModItem is MiningRemote, "direct miner recall");
    }

    private static void CheckSnapshots()
    {
        var source = new MiningStation { Depth = 2400, Reach = 500 };
        source.Plan();
        var client = new MiningStation();
        for (int i = 0; i < 32; i++)
        {
            var unit = new Miner { Cargo = MiningStation.Empty(60) };
            unit.Cargo[0] = new Item(ItemID.StoneBlock, i + 1);
            source.Fleet.Add(unit);
        }
        var selected = source.Fleet[17];
        source.Routes[0].Obstacle = new Point(105, 102);
        source.Routes[0].ProblemKey = "Blocked";
        void Refresh()
        {
            using var data = new MemoryStream();
            using var writer = new BinaryWriter(data);
            source.WriteUi(writer, selected);
            Check(data.Length < 8192, "sparse mine snapshot");
            data.Position = 0;
            using var reader = new BinaryReader(data);
            client.ReadUi(reader);
            Check(data.Position == data.Length && client.Routes[0].ProblemKey == "Blocked", "snapshot boundaries");
        }
        Refresh();
        Miner owner = client.Fleet[17];
        Check(owner.Cargo[0].stack == 18 && client.Fleet[16].UiUsed == 1, "selected cargo");
        source.Fleet.RemoveAt(0);
        selected.Cargo[0].stack = 32;
        Refresh();
        Check(client.Fleet[16] == owner && owner.Cargo[0].stack == 32, "cargo owner after index change");
    }
}

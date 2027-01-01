// Runs during the isolated server's setup, with the test sockets from RobotUiChecks.
using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using VeejaRobotAssistant.Content.Robots.Shared;
using VeejaRobotAssistant.Content.Robots.Woodland;

namespace VeejaRobotAssistant;

internal static partial class RobotUi
{
    private static void CheckWorkers()
    {
        var mod = ModContent.GetInstance<VeejaRobotAssistant>();
        var registry = ModContent.GetInstance<RobotRegistry>();
        var old = Main.player[0];
        var oldSecond = Main.player[1];
        var first = new Player { active = true, whoAmI = 0, Center = new Vector2(11000, 7600) };
        var second = new Player { active = true, whoAmI = 1, Center = first.Center };
        Main.player[0] = first;
        Main.player[1] = second;
        int folded = ModContent.ItemType<WoodlandSentinelRemote>();
        WoodlandSentinelRobot[] Workers() => Main.npc.Where(n => n.active).Select(n => n.ModNPC)
            .OfType<WoodlandSentinelRobot>().ToArray();
        void Deploy(byte slot)
        {
            using var data = new MemoryStream();
            using var writer = new BinaryWriter(data);
            writer.Write((byte)VeejaRobotAssistant.PacketType.DeployRobot);
            writer.Write(slot);
            writer.Write(folded);
            data.Position = 0;
            mod.HandlePacket(new BinaryReader(data), first.whoAmI);
            Check(data.Position == data.Length, "consumed deployment");
        }
        void SendUi(Player player, UiAction action, Action<BinaryWriter>? payload = null, uint id = 25)
        {
            using var data = new MemoryStream();
            using var writer = new BinaryWriter(data);
            writer.Write((byte)action);
            writer.Write(id);
            payload?.Invoke(writer);
            data.Position = 0;
            ReceiveServer(player, new BinaryReader(data));
            Check(data.Position == data.Length, "consumed worker request");
        }
        try
        {
            first.inventory[0] = new Item(folded);
            first.inventory[1] = new Item(folded);
            Deploy(1);
            first.dead = true;
            Deploy(0);
            first.dead = false;
            Check(Workers().Length == 0 && !first.inventory[0].IsAir, "stale and dead deployment");
            Deploy(0);
            Deploy(0);
            var robot = Workers().Single();
            Check(first.inventory[0].IsAir && robot.TreeMask == 255 && robot.AutomationEnabled, "deploy once");
            robot.Rename("Pine");
            robot.InventoryItems[0] = new Item(ItemID.BorealWood, 11);
            robot.InventoryItems[1] = new Item(ItemID.Acorn, 6);
            void Open(BinaryWriter w) { w.Write(robot.NPC.whoAmI); w.Write((byte)UiKind.Worker); }
            void Take(BinaryWriter w) { w.Write((byte)UiStore.Cargo); w.Write((ushort)0); w.Write((byte)UiClick.Left); }
            void Disable(BinaryWriter w) { w.Write((byte)WoodKind.Palm); w.Write(false); }
            SendUi(first, UiAction.OpenNpc, Open);
            SendUi(second, UiAction.OpenNpc, Open);
            void WorkRequest(Player player, VeejaRobotAssistant.PacketType type, byte value, string? id = null)
            {
                using var data = new MemoryStream();
                using var writer = new BinaryWriter(data);
                writer.Write((byte)type);
                writer.Write(robot.NPC.whoAmI);
                writer.Write(id ?? robot.DeploymentId);
                writer.Write(value);
                data.Position = 0;
                mod.HandlePacket(new BinaryReader(data), player.whoAmI);
                Check(data.Position == data.Length, "consumed work request");
            }
            const VeejaRobotAssistant.PacketType upgrade = VeejaRobotAssistant.PacketType.UpgradeWork;
            const VeejaRobotAssistant.PacketType logging = VeejaRobotAssistant.PacketType.WorkLogging;
            first.inventory[8] = new Item(ItemID.IronBar, 8);
            second.inventory[8] = new Item(ItemID.LeadBar, 8);
            WorkRequest(first, upgrade, 1, "old");
            Check(robot.Work.Level == 1 && !robot.Work.Logging, "ignore stale upgrade");
            WorkRequest(first, upgrade, 1);
            WorkRequest(second, upgrade, 1);
            Check(robot.Work.Level == 2 && first.inventory[8].IsAir && second.inventory[8].stack == 8, "pay once");
            first.inventory[8] = new Item(ItemID.GoldBar, 23);
            WorkRequest(first, upgrade, 2);
            WorkRequest(first, upgrade, 3);
            Check(robot.Work.Level == 3 && first.inventory[8].stack == 15, "short payment");
            first.inventory[9] = new Item(ItemID.PlatinumBar);
            WorkRequest(first, upgrade, 3);
            WorkRequest(first, upgrade, 4);
            Check(robot.Work.Level == 4 && first.inventory[8].IsAir && first.inventory[9].IsAir, "work cap");
            WorkRequest(first, logging, 1);
            robot.Work.Advance(WorkState.Idle);
            robot.Work.Advance(WorkState.Busy);
            robot.Work.Record(false);
            void Move(int dx)
            {
                using var data = new MemoryStream();
                using var writer = new BinaryWriter(data);
                writer.Write((byte)VeejaRobotAssistant.PacketType.MoveWorkArea);
                writer.Write(robot.NPC.whoAmI);
                writer.Write(dx);
                writer.Write(0);
                data.Position = 0;
                mod.HandlePacket(new BinaryReader(data), first.whoAmI);
                Check(data.Position == data.Length, "consumed movement");
            }
            int start = robot.WorkCenter.X;
            Move(1);
            Move(int.MinValue);
            Check(robot.WorkCenter.X == start + 1, "move one tile in active session");
            Move(-1);
            SendUi(first, UiAction.SetTree, Disable, 24);
            SendUi(first, UiAction.SetTree, w => { w.Write(byte.MaxValue); w.Write(false); });
            Check(robot.TreeMask == 255, "stale or invalid filter");
            SendUi(first, UiAction.SetTree, Disable);
            SendUi(second, UiAction.SetTree, Disable);
            Check(robot.TreeMask == 247, "concurrent filter is idempotent");
            using var state = new MemoryStream();
            robot.SendExtraAI(new BinaryWriter(state));
            var mirror = new NPC();
            mirror.SetDefaults(ModContent.NPCType<WoodlandSentinelRobot>());
            state.Position = 0;
            var replica = (WoodlandSentinelRobot)mirror.ModNPC;
            replica.ReceiveExtraAI(new BinaryReader(state));
            Check(replica.Work.Level == 4 && replica.Work.IdleTicks == 1 && replica.Work.Harvests == 1 &&
                replica.Work.Logging, "work stats sync");
            Check(replica.DeploymentId == robot.DeploymentId && replica.TreeMask == 247 && state.Position == state.Length, "synced tree mask");
            SendUi(first, UiAction.Click, Take);
            SendUi(second, UiAction.Click, Take);
            Check(sessions[0]!.Held.stack == 11 && sessions[1]!.Held.IsAir, "one worker withdrawal");
            CheckWorkerClient(robot, mirror, sessions[0]!.Previous!, sessions[1]!.Previous!);
            SendUi(first, UiAction.Close);
            WorkRequest(first, logging, 0);
            Check(robot.Work.Logging, "closed window cannot change diagnostics");
            WorkRequest(second, logging, 0);
            Check(!robot.Work.Logging, "stop diagnostics");
            Move(1);
            Check(robot.WorkCenter.X == start, "closed viewer cannot use another player's session");
            Check(IsOpen(robot.NPC.whoAmI) && first.inventory[0].stack == 11, "second viewer still open");
            int drop = Item.NewItem(first.GetSource_GiftOrReward(), robot.NPC.Hitbox, ItemID.Acorn, 2);
            Main.item[drop].Center = robot.NPC.Center;
            robot.AI();
            Check(Main.item[drop].active && robot.InventoryItems[1].stack == 6, "paused while viewed");
            robot.NPC.velocity = new Vector2(.05f, 0);
            robot.NPC.netUpdate = false;
            robot.AI();
            Check(robot.NPC.velocity == Vector2.Zero && robot.NPC.netUpdate, "sync flight stop without a state change");
            robot.NPC.netUpdate = false;
            robot.AI();
            Check(!robot.NPC.netUpdate, "stationary robot does not repeat the stop packet");
            SendUi(second, UiAction.Close);
            robot.AI();
            robot.AI();
            Check(!IsOpen(robot.NPC.whoAmI) && !Main.item[drop].active &&
                robot.InventoryItems[1].stack == 8 && robot.AutomationEnabled, "resume after last viewer");
            var snapshot = new TagCompound();
            registry.SaveWorldData(snapshot);
            registry.ClearWorld();
            robot.NPC.active = false;
            registry.LoadWorldData(snapshot);
            registry.PostUpdateNPCs();
            registry.PostUpdateNPCs();
            robot = Workers().Single();
            Check(robot.Work.Level == 4 && robot.TreeMask == 247 && robot.InventoryItems[0].IsAir &&
                robot.InventoryItems[1].stack == 8 && robot.CustomName == "Pine", "registry reload");
            void Recall(string deployment)
            {
                using var data = new MemoryStream();
                using var writer = new BinaryWriter(data);
                writer.Write((byte)VeejaRobotAssistant.PacketType.RecallRobot);
                writer.Write(robot.NPC.whoAmI);
                writer.Write(deployment);
                data.Position = 0;
                mod.HandlePacket(new BinaryReader(data), first.whoAmI);
                Check(data.Position == data.Length, "consumed recall");
            }
            Recall(Guid.NewGuid().ToString("N"));
            Check(robot.NPC.active, "old deployment cannot recall a replacement");
            Recall(replica.DeploymentId);
            Recall(replica.DeploymentId);
            registry.PostUpdateNPCs();
            Check(Workers().Length == 0, "recall not resurrected");
            Item packed = Main.item.Single(i => i is { active: true } && i.type == folded);
            using var bytes = new MemoryStream();
            ItemIO.Send(packed, new BinaryWriter(bytes), true, true);
            packed.TurnToAir();
            bytes.Position = 0;
            first.inventory[0] = ItemIO.Receive(new BinaryReader(bytes), true, true);
            var foldedSave = ItemIO.Save(first.inventory[0]);
            first.inventory[0] = ItemIO.Load(foldedSave);
            first.position.X += 500;
            Deploy(0);
            robot = Workers().Single();
            Check(robot.Work.Level == 4 && robot.TreeMask == 247 && robot.CustomName == "Pine" && robot.InventoryItems[1].stack == 8 &&
                robot.WorkCenter.X == first.Center.ToTileCoordinates().X, "packed network round trip and redeploy");
            SendUi(second, UiAction.OpenNpc, Open);
            Check(!IsOpen(robot.NPC.whoAmI), "old location out of range");
            SendUi(first, UiAction.OpenNpc, Open);
            SendUi(first, UiAction.Click, w => { w.Write((byte)UiStore.Cargo); w.Write((ushort)1); w.Write((byte)UiClick.Left); });
            int Acorns() => Main.item.Where(i => i.active && i.type == ItemID.Acorn).Sum(i => i.stack);
            int before = Acorns();
            first.active = false;
            TickServer(first);
            End(first, disconnected: true);
            Check(!IsOpen(robot.NPC.whoAmI) && Acorns() == before + 8, "inactive viewer drops once");
            Console.WriteLine("checked worker deployment, two viewers, filters, registry reload, recall and redeployment");
        }
        finally
        {
            End(first);
            End(second);
            foreach (var robot in Workers()) robot.NPC.active = false;
            registry.ClearWorld();
            Main.player[0] = old;
            Main.player[1] = oldSecond;
        }
    }

    // Feed the actual two server replies through the client assembler with an independent NPC replica.
    private static void CheckWorkerClient(WoodlandSentinelRobot worker, NPC mirror, byte[] first, byte[] second)
    {
        int index = worker.NPC.whoAmI;
        int mode = Main.netMode;
        uint originalRequest = request;
        var replica = (WoodlandSentinelRobot)mirror.ModNPC;
        void Receive(uint id, byte[] data, int start, int count)
        {
            using var bytes = new MemoryStream();
            using var writer = new BinaryWriter(bytes);
            writer.Write((byte)VeejaRobotAssistant.PacketType.Ui);
            writer.Write(id);
            writer.Write(start + count == data.Length);
            writer.Write((ushort)count);
            writer.Write(data, start, count);
            bytes.Position = 0;
            ModContent.GetInstance<VeejaRobotAssistant>().HandlePacket(new BinaryReader(bytes), 256);
            Check(bytes.Position == bytes.Length, "client read complete");
        }
        try
        {
            Main.netMode = NetmodeID.MultiplayerClient;
            Main.npc[index] = mirror;
            ResetClient();
            request = 25;
            clientOpen = true;
            int split = first.Length / 2;
            Receive(25, first, 0, split);
            Check(Cursor.IsAir && replica.InventoryItems[1].IsAir, "partial reply invisible");
            Receive(24, second, 0, second.Length);
            Receive(25, first, split, first.Length - split);
            Check(Cursor.type == ItemID.BorealWood && Cursor.stack == 11 &&
                replica.InventoryItems[0].IsAir && replica.InventoryItems[1].stack == 6,
                "client cursor and cargo agree");
            replica.InventoryItems[1].stack--;
            Check(worker.InventoryItems[1].stack == 6, "client cannot mutate server stack");
            Receive(25, [0], 0, 1);
            Check(!SessionOpen && Cursor.IsAir, "close clears preview");
            clientOpen = true;
            request = 26;
            Receive(25, first, 0, first.Length);
            Receive(26, second, 0, second.Length);
            Check(Cursor.IsAir && replica.InventoryItems[0].IsAir && replica.InventoryItems[1].stack == 6,
                "other viewer and stale reply");
            Console.WriteLine("checked client packet decoding, split replies, two cursors, late responses and close");
        }
        finally
        {
            ResetClient();
            request = originalRequest;
            Main.npc[index] = worker.NPC;
            Main.netMode = mode;
        }
    }
}

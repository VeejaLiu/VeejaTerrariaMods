using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using VeejaRobotAssistant.Content.Robots.Combat;
using VeejaRobotAssistant.Content.Robots.Mining;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant;

internal static partial class RobotUi
{
    private sealed class Session(uint id, UiKind kind, int target, ModNPC? robot, Point desk)
    {
        internal readonly uint Id = id;
        internal readonly UiKind Kind = kind;
        internal readonly int Target = target;
        internal readonly ModNPC? Robot = robot;
        internal readonly Point Desk = desk;
        internal Item Held = new();
        internal bool Opening = true;
        internal int RetryResult = -1;
        internal ulong LastSeen = Main.GameUpdateCount;
        internal byte[]? Previous;
    }

    private static readonly Session?[] sessions = new Session[Main.maxPlayers];

    internal static bool IsOpen(int npcIndex)
    {
        if (Main.netMode != NetmodeID.Server) return false;
        foreach (Session? session in sessions)
            if (session != null && session.Target == npcIndex &&
                ReferenceEquals(session.Robot, Main.npc[npcIndex].ModNPC))
                return true;
        return false;
    }

    private static bool Valid(Player player, Session session)
    {
        if (!player.active || player.dead || Main.GameUpdateCount - session.LastSeen > 300) return false;
        if (session.Robot == null)
            return session.Kind == UiKind.Mine && MiningStation.Current.Desk == session.Desk &&
                MiningStation.Current.Connected && player.WithinRange(session.Desk.ToWorldCoordinates(), 240);
        NPC npc = Main.npc[session.Target];
        if (!npc.active || !ReferenceEquals(npc.ModNPC, session.Robot)) return false;
        return session.Robot switch
        {
            CombatSentinel combat => combat.CanManage(player),
            MiningTerminal terminal => terminal.Unit != null && MiningStation.Current.Fleet.Contains(terminal.Unit)
                && player.WithinRange(npc.Center, 320),
            IStorageRobot => player.WithinRange(npc.Center, 400),
            _ => false
        };
    }

    internal static bool ManagesWorker(Player player, int index) =>
        sessions[player.whoAmI] is { Kind: UiKind.Worker } session &&
        session.Target == index && Valid(player, session);

    internal static void TickServer(Player player)
    {
        if (sessions[player.whoAmI] is Session session && !Valid(player, session))
            End(player, disconnected: !player.active);
    }

    internal static void End(Player player, bool disconnected = false)
    {
        int who = player.whoAmI;
        if ((uint)who >= sessions.Length || sessions[who] is not Session session) return;
        sessions[who] = null;
        // A disconnected character cannot receive inventory sync. Leave the real item in the world.
        if (!session.Held.IsAir)
        {
            Item rest = disconnected ? session.Held : RobotUiSlots.Withdraw(player, session.Held);
            if (!rest.IsAir)
                player.QuickSpawnItem(player.GetSource_Misc("RobotUi"), rest, rest.stack);
        }
        if (!disconnected) SendSnapshot(who, session.Id, [0]);
    }

    internal static void ResetWorld()
    {
        ResetClient();
        if (Main.netMode == NetmodeID.Server)
            for (int i = 0; i < sessions.Length; i++)
                if (sessions[i] != null) End(Main.player[i], !Main.player[i].active);
        Array.Clear(sessions);
    }

    private static Session? ForRobot(Player player, uint id, int index, UiKind kind)
    {
        if ((uint)index >= Main.maxNPCs) return null;
        ModNPC? robot = Main.npc[index].ModNPC;
        if (!((kind == UiKind.Worker && robot is IStorageRobot) ||
            (kind == UiKind.Combat && robot is CombatSentinel) ||
            (kind == UiKind.Mine && robot is MiningTerminal))) return null;
        var session = new Session(id, kind, index, robot, default);
        return Valid(player, session) ? session : null;
    }

    private static Session? ForMine(Player player, uint id, Point desk, int terminal)
    {
        if (terminal >= 0) return ForRobot(player, id, terminal, UiKind.Mine);
        if (terminal != -1 || player.dead || !WorldGen.InWorld(desk.X, desk.Y, 10) ||
            !player.WithinRange(desk.ToWorldCoordinates(), 240)) return null;
        Tile tile = Main.tile[desk.X, desk.Y];
        if (!tile.HasTile || !MiningControlTile.IsComputer(tile) || tile.TileFrameX != 0 ||
            tile.TileFrameY != 0 || !MiningStation.Current.Connect(desk)) return null;
        return new Session(id, UiKind.Mine, -1, null, desk);
    }

    private static void RecallServer(Player player, uint id, int index, UiKind kind)
    {
        Session? target = ForRobot(player, id, index, kind);
        if (target == null) return;
        if (sessions[player.whoAmI] is Session current)
        {
            if (current.Id != id || current.Robot != target.Robot) return;
            End(player);
        }
        if (target.Robot is CombatSentinel combat) combat.Recall(player);
        else if (target.Robot is MiningTerminal { Unit: Miner miner })
            MiningStation.Current.Recall(player, miner);
    }

    internal static void ReceiveServer(Player player, BinaryReader packet)
    {
        var action = (UiAction)packet.ReadByte();
        uint id = packet.ReadUInt32();
        // tML requires consuming the whole request even if a close, timeout or
        // another player removing the robot has already invalidated it.
        int length = action switch
        {
            UiAction.OpenNpc or UiAction.Recall => 5,
            UiAction.OpenMine => 12,
            UiAction.Click => 4,
            UiAction.ShiftDeposit or UiAction.Inventory or UiAction.CombatSet or UiAction.SetTree => 2,
            UiAction.WithdrawAll or UiAction.CombatUpgrade or UiAction.CombatCargo => 1,
            UiAction.Mine => 17,
            _ => 0
        };
        byte[] payload = packet.ReadBytes(length);
        if (!player.active || payload.Length != length || !Enum.IsDefined(action)) return;
        using var reader = new BinaryReader(new MemoryStream(payload));
        int who = player.whoAmI;
        if (action == UiAction.Recall)
        {
            RecallServer(player, id, reader.ReadInt32(), (UiKind)reader.ReadByte());
            return;
        }
        if (action is UiAction.OpenNpc or UiAction.OpenMine)
        {
            End(player);
            sessions[who] = action == UiAction.OpenNpc
                ? ForRobot(player, id, reader.ReadInt32(), (UiKind)reader.ReadByte())
                : ForMine(player, id, new Point(reader.ReadInt32(), reader.ReadInt32()), reader.ReadInt32());
            // The miner's Manage button can also open the station while in range.
            // The separate Pack button always requests just this miner.
            if (action == UiAction.OpenNpc && sessions[who]?.Robot is MiningTerminal)
            {
                var station = MiningStation.Current;
                if (station.Connected && player.WithinRange(station.Desk.ToWorldCoordinates(), 240))
                    sessions[who] = ForMine(player, id, station.Desk, -1) ?? sessions[who];
            }
        }
        Session? session = sessions[who];
        if (session == null || session.Id != id)
        {
            SendSnapshot(who, id, [0]);
            return;
        }
        if (action == UiAction.Close || !Valid(player, session))
        {
            End(player);
            return;
        }
        session.LastSeen = Main.GameUpdateCount;
        if (session.Robot is not MiningTerminal)
            Apply(player, session, action, reader);
        if (!Valid(player, session)) End(player);
        else Reply(player, session, action == UiAction.Refresh);
    }

    private static void Reply(Player player, Session session, bool refresh)
    {
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        writer.Write(true);
        ItemIO.Send(session.Held, writer, true, true);
        writer.Write((byte)session.Kind);
        if (session.Kind == UiKind.Worker) WriteWorker(writer, session.Target);
        else if (session.Kind == UiKind.Combat) WriteCombat(writer, session.Target);
        else
        {
            var miner = (session.Robot as MiningTerminal)?.Unit;
            MiningStation.Current.WriteUi(writer, miner);
            writer.Write(session.Opening);
            writer.Write(miner?.UiId ?? -1);
            writer.Write(session.RetryResult);
            session.RetryResult = -1;
        }
        session.Opening = false;
        byte[] data = bytes.ToArray();
        if (refresh && data.AsSpan().SequenceEqual(session.Previous)) return;
        session.Previous = data;
        SendSnapshot(player.whoAmI, session.Id, data);
    }

    // tML frames are limited to 64 KiB. TCP preserves the order of chunks.
    private static void SendSnapshot(int who, uint id, byte[] data)
    {
        const int chunk = 48000;
        for (int offset = 0; offset < data.Length; offset += chunk)
        {
            int length = Math.Min(chunk, data.Length - offset);
            var packet = ModContent.GetInstance<VeejaRobotAssistant>().GetPacket();
            packet.Write((byte)VeejaRobotAssistant.PacketType.Ui);
            packet.Write(id);
            packet.Write(offset + length == data.Length);
            packet.Write((ushort)length);
            packet.Write(data, offset, length);
            packet.Send(who);
        }
    }
}

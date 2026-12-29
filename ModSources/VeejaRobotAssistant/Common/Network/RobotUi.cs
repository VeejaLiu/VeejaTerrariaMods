using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using VeejaRobotAssistant.Content.Robots.Mining;

namespace VeejaRobotAssistant;

internal enum UiKind : byte { Worker, Combat, Mine }
internal enum UiStore : byte { Cargo, Tackle, Combat, Supplies }
internal enum UiClick : byte { Left, Right, Shift }
internal enum UiAction : byte
{
    OpenNpc, OpenMine, Close, Refresh,
    Click, ShiftDeposit, Inventory, WithdrawAll,
    CombatSet, Recall, CombatUpgrade, CombatCargo,
    Mine, SetTree
}
internal enum MineAction : byte
{
    Confirm, Resize, Start, Upgrade, Import, Retry, Pack, Pick, Stop
}

internal static partial class RobotUi
{
    internal static bool Remote => Main.netMode == NetmodeID.MultiplayerClient;
    private static Item clientHeld = new();
    private static bool clientOpen;
    private static uint request;
    private static int refresh;
    private static readonly MemoryStream incoming = new();

    internal static Item Cursor => Remote && clientOpen ? clientHeld : Main.mouseItem;
    internal static bool BlocksInventory => Remote && clientOpen;
    internal static bool SessionOpen => clientOpen;

    private static bool Begin()
    {
        if (!Remote || !Main.mouseItem.IsAir || clientOpen) return false;
        request++;
        clientOpen = true;
        refresh = 0;
        return true;
    }

    internal static void OpenNpc(int npcIndex, UiKind kind)
    {
        if (!Begin()) return;
        Send(UiAction.OpenNpc, packet =>
        {
            packet.Write(npcIndex);
            packet.Write((byte)kind);
        });
    }

    internal static void OpenMine(Point desk, int terminal)
    {
        if (!Begin()) return;
        Send(UiAction.OpenMine, packet =>
        {
            packet.Write(desk.X);
            packet.Write(desk.Y);
            packet.Write(terminal);
        });
    }

    internal static void Recall(int npcIndex, UiKind kind)
    {
        if (!Remote) return;
        Send(UiAction.Recall, packet =>
        {
            packet.Write(npcIndex);
            packet.Write((byte)kind);
        });
    }

    internal static void ResetClient()
    {
        clientOpen = false;
        clientHeld = new Item();
        incoming.SetLength(0);
    }

    internal static void Close()
    {
        if (!Remote || !clientOpen) return;
        Send(UiAction.Close, _ => { });
        ResetClient();
    }

    internal static void TickRefresh()
    {
        if (!Remote || !clientOpen) return;
        if (Main.LocalPlayer.dead || !Main.mouseItem.IsAir)
        {
            Close();
            return;
        }
        if (++refresh < 30) return;
        refresh = 0;
        Send(UiAction.Refresh, _ => { });
    }

    internal static void Click(UiStore store, int slot, UiClick click)
    {
        if (!Remote) return;
        Send(UiAction.Click, packet =>
        {
            packet.Write((byte)store);
            packet.Write((ushort)slot);
            packet.Write((byte)click);
        });
    }

    internal static void ShiftDeposit(int playerSlot, bool mineUpgrades = false)
    {
        if (!Remote) return;
        Send(UiAction.ShiftDeposit, packet =>
        {
            packet.Write((byte)playerSlot);
            packet.Write(mineUpgrades);
        });
    }

    internal static void InventoryClick(int slot, UiClick click)
    {
        if (Remote) Send(UiAction.Inventory, packet =>
        {
            packet.Write((byte)slot);
            packet.Write((byte)click);
        });
    }

    internal static void WithdrawAll(bool tackle)
    {
        if (Remote) Send(UiAction.WithdrawAll, packet => packet.Write(tackle));
    }

    internal static void SetTree(byte kind, bool value) =>
        Send(UiAction.SetTree, packet => { packet.Write(kind); packet.Write(value); });

    internal static void CombatSet(byte field, byte value)
    {
        if (Remote) Send(UiAction.CombatSet, packet => { packet.Write(field); packet.Write(value); });
    }

    internal static void CombatUpgrade(int tier) => Send(UiAction.CombatUpgrade, p => p.Write((byte)tier));
    internal static void CombatCargo(int level) => Send(UiAction.CombatCargo, p => p.Write((byte)level));

    internal static void Mine(MineAction action, int a = 0, int b = 0, int c = 0, int d = 0)
    {
        if (!Remote) return;
        Send(UiAction.Mine, packet =>
        {
            packet.Write((byte)action);
            packet.Write(a); packet.Write(b); packet.Write(c); packet.Write(d);
        });
    }

    private static void Send(UiAction action, System.Action<ModPacket> write)
    {
        if (!Remote || (!clientOpen && action != UiAction.Recall)) return;
        var packet = ModContent.GetInstance<VeejaRobotAssistant>().GetPacket();
        packet.Write((byte)VeejaRobotAssistant.PacketType.Ui);
        packet.Write((byte)action);
        packet.Write(request);
        write(packet);
        packet.Send();
    }

    internal static void ReceiveClient(BinaryReader packet)
    {
        uint id = packet.ReadUInt32();
        bool last = packet.ReadBoolean();
        byte[] data = packet.ReadBytes(packet.ReadUInt16());
        if (!clientOpen || id != request) return;
        incoming.Write(data);
        if (!last) return;
        using var reader = new BinaryReader(new MemoryStream(incoming.ToArray()));
        incoming.SetLength(0);
        if (!reader.ReadBoolean())
        {
            ResetClient();
            return;
        }
        clientHeld = ItemIO.Receive(reader, true, true);
        UiKind kind = (UiKind)reader.ReadByte();
        if (kind == UiKind.Worker) ReadWorker(reader);
        else if (kind == UiKind.Combat) ReadCombat(reader);
        else
        {
            MiningStation.Current.ReadUi(reader);
            bool open = reader.ReadBoolean();
            int miner = reader.ReadInt32();
            int skipped = reader.ReadInt32();
            var ui = ModContent.GetInstance<MiningUI>();
            if (open) ui.OpenFromNetwork(miner);
            if (skipped >= 0) ui.SetRetry(skipped);
        }
    }
}

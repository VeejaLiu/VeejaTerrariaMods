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

namespace VeejaRobotAssistant;

internal static partial class RobotUi
{
    private static void WriteWorker(BinaryWriter packet, int index)
    {
        packet.Write(index);
        var worker = (IStorageRobot)Main.npc[index].ModNPC;
        packet.Write((ushort)worker.InventoryItems.Length);
        foreach (Item item in worker.InventoryItems)
            ItemIO.Send(item, packet, true, true);
        bool fishing = worker is FishingSentinelRobot;
        packet.Write(fishing);
        if (fishing)
            foreach (Item item in ((FishingSentinelRobot)worker).Tackle.Slots)
                ItemIO.Send(item, packet, true, true);
    }

    private static void ReadWorker(BinaryReader reader)
    {
        int index = reader.ReadInt32();
        int count = reader.ReadUInt16();
        Item[] incoming = new Item[count];
        for (int i = 0; i < count; i++)
            incoming[i] = ItemIO.Receive(reader, true, true);
        bool fishing = reader.ReadBoolean();
        Item[] tackle = new Item[FishingTackle.SlotCount];
        if (fishing)
            for (int i = 0; i < tackle.Length; i++)
                tackle[i] = ItemIO.Receive(reader, true, true);
        if ((uint)index >= Main.maxNPCs || Main.npc[index].ModNPC is not IStorageRobot worker)
            return;
        worker.ApplyRemoteInventory(incoming);
        if (fishing && worker is FishingSentinelRobot fish)
            for (int i = 0; i < tackle.Length; i++)
                fish.Tackle.Slots[i] = tackle[i];
    }

    private static void WriteCombat(BinaryWriter packet, int index)
    {
        packet.Write(index);
        var combat = (CombatSentinel)Main.npc[index].ModNPC;
        packet.Write((byte)combat.Kit.Tier);
        packet.Write(combat.Kit.Durability);
        packet.Write(combat.Kit.RepairTicks);
        packet.Write((byte)combat.Kit.Mode);
        packet.Write((byte)combat.Kit.Priority);
        packet.Write((byte)combat.Kit.PatrolTiles);
        packet.Write(combat.Kit.AutoLoot);
        packet.Write(combat.Anchor.X);
        packet.Write(combat.Anchor.Y);
        packet.Write((ushort)combat.Kit.Items.Length);
        foreach (Item item in combat.Kit.Items)
            ItemIO.Send(item, packet, true, true);
    }

    private static void ReadCombat(BinaryReader reader)
    {
        int index = reader.ReadInt32();
        byte tier = reader.ReadByte();
        int durability = reader.ReadInt32();
        int repair = reader.ReadInt32();
        var mode = (CombatMode)reader.ReadByte();
        var priority = (TargetPriority)reader.ReadByte();
        byte patrol = reader.ReadByte();
        bool loot = reader.ReadBoolean();
        float ax = reader.ReadSingle(), ay = reader.ReadSingle();
        int count = reader.ReadUInt16();
        Item[] items = new Item[count];
        for (int i = 0; i < count; i++)
            items[i] = ItemIO.Receive(reader, true, true);
        if ((uint)index >= Main.maxNPCs || Main.npc[index].ModNPC is not CombatSentinel combat)
            return;
        combat.Kit.Tier = tier;
        combat.Kit.Durability = durability;
        combat.Kit.RepairTicks = repair;
        combat.Kit.Mode = mode;
        combat.Kit.Priority = priority;
        combat.Kit.PatrolTiles = patrol;
        combat.Kit.AutoLoot = loot;
        combat.ApplyAnchor(new Vector2(ax, ay));
        if (combat.Kit.Items.Length != items.Length)
            combat.Kit.Items = items;
        else
            for (int i = 0; i < items.Length; i++)
                combat.Kit.Items[i] = items[i];
    }
}

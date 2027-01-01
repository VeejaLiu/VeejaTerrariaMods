using VeejaRobotAssistant.Content.Robots.Shared;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace VeejaRobotAssistant.Content.Robots.Woodland;

// Bit positions persist on the NPC and the folded item. Keep the order stable.
internal enum WoodKind : byte { Forest, Hallow, Boreal, Palm, Mahogany, Ebon, Shade, Ash, Count }

internal static class WoodlandTrees
{
    internal const byte All = byte.MaxValue;
    internal const string SaveKey = "woodlandTrees";
    internal static byte Load(TagCompound tag) => tag.ContainsKey(SaveKey)
        ? tag.GetByte(SaveKey) : (byte)3; // Legacy sentinels only tended forest and Hallow.

    internal static int Wood(WoodKind kind) => kind switch
    {
        WoodKind.Forest => ItemID.Wood,
        WoodKind.Hallow => ItemID.Pearlwood,
        WoodKind.Boreal => ItemID.BorealWood,
        WoodKind.Palm => ItemID.PalmWood,
        WoodKind.Mahogany => ItemID.RichMahogany,
        WoodKind.Ebon => ItemID.Ebonwood,
        WoodKind.Shade => ItemID.Shadewood,
        WoodKind.Ash => ItemID.AshWood,
        _ => ItemID.None
    };

    internal static WoodKind Kind(ushort soil) => soil switch
    {
        TileID.Dirt or TileID.Grass => WoodKind.Forest,
        TileID.HallowedGrass => WoodKind.Hallow,
        TileID.SnowBlock => WoodKind.Boreal,
        TileID.Sand or TileID.Ebonsand or TileID.Crimsand or TileID.Pearlsand => WoodKind.Palm,
        TileID.JungleGrass => WoodKind.Mahogany,
        TileID.CorruptGrass or TileID.CorruptJungleGrass => WoodKind.Ebon,
        TileID.CrimsonGrass or TileID.CrimsonJungleGrass => WoodKind.Shade,
        TileID.AshGrass => WoodKind.Ash,
        _ => WoodKind.Count
    };

    // All palms share one switch. Their actual drop follows the sand variant.
    internal static int Drop(ushort soil) => soil switch
    {
        TileID.Pearlsand => ItemID.Pearlwood,
        TileID.Ebonsand => ItemID.Ebonwood,
        TileID.Crimsand => ItemID.Shadewood,
        _ => Wood(Kind(soil))
    };

    internal static ushort Trunk(WoodKind kind) => kind switch
    {
        WoodKind.Palm => TileID.PalmTree,
        WoodKind.Ash => TileID.TreeAsh,
        _ => TileID.Trees
    };
}

public sealed partial class WoodlandSentinelRobot
{
    internal byte TreeMask { get; private set; } = WoodlandTrees.All;
    internal bool Manages(WoodKind kind) => kind < WoodKind.Count && (TreeMask & (1 << (int)kind)) != 0;

    internal void SetTree(WoodKind kind, bool value)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient || kind >= WoodKind.Count || Manages(kind) == value)
            return;
        byte bit = (byte)(1 << (int)kind);
        TreeMask = (byte)(value ? TreeMask | bit : TreeMask & ~bit);
        ResetJobsForRescan();
    }

    internal void RestoreTrees(byte mask) => TreeMask = mask;

    public override void SaveData(TagCompound tag)
    {
        base.SaveData(tag);
        tag[WoodlandTrees.SaveKey] = TreeMask;
    }

    public override void LoadData(TagCompound tag)
    {
        base.LoadData(tag);
        TreeMask = WoodlandTrees.Load(tag);
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(TreeMask);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        TreeMask = reader.ReadByte();
    }

    private static bool IsForestItem(Item item)
    {
        if (item.type == ItemID.Acorn) return true;
        for (WoodKind kind = 0; kind < WoodKind.Count; kind++)
            if (item.type == WoodlandTrees.Wood(kind)) return true;
        return false;
    }

    private bool TryGetTreeRoot(Point16 point, out int height)
    {
        height = 0;
        if (!WorldGen.InWorld(point.X, point.Y, 5) || !InForest(point)) return false;
        Tile soil = Main.tile[point.X, point.Y];
        if (!soil.HasTile || soil.IsActuated) return false;
        WoodKind kind = WoodlandTrees.Kind(soil.TileType);
        if (!Manages(kind)) return false;
        ushort trunk = WoodlandTrees.Trunk(kind);
        height = GetTrunkHeight(point.X, point.Y, trunk);
        if (height == 0) return false;

        // Ignore side roots even when the main column is on disabled soil or outside the area.
        if (kind != WoodKind.Palm && (GetTrunkHeight(point.X - 1, point.Y, trunk) >= height ||
            GetTrunkHeight(point.X + 1, point.Y, trunk) > height)) return false;

        // A partially filled stack of unrelated items cannot hold the wood.
        int wood = WoodlandTrees.Drop(soil.TileType);
        if (Array.Exists(inventory, slot => slot.IsAir || (slot.type == wood && slot.stack < slot.maxStack))) return true;
        waitReason = WorkState.Space;
        return false;
    }

    private static int GetTrunkHeight(int x, int soilY, ushort trunk)
    {
        int height = 0;
        for (int y = soilY - 1; y >= Math.Max(0, soilY - MaximumTreeTrunkSearchHeight); y--)
        {
            Tile tile = Main.tile[x, y];
            if (!tile.HasTile || tile.TileType != trunk || tile.IsHalfBlock) break;
            height++;
        }
        return height;
    }
}

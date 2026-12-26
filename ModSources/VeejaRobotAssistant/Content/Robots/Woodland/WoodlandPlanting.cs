using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace VeejaRobotAssistant.Content.Robots.Woodland;

public sealed partial class WoodlandSentinelRobot
{
    private static bool IsWeed(Tile tile) => tile.HasTile && tile.TileType is
        TileID.Plants or TileID.Plants2 or TileID.HallowedPlants or TileID.HallowedPlants2 or
        TileID.JunglePlants or TileID.CorruptPlants or TileID.CrimsonPlants or TileID.AshPlants;

    private bool CanQueueSaplingAt(Point16 point)
    {
        if (!WorldGen.InWorld(point.X, point.Y, MinimumSaplingClearance + 2) || !InForest(point))
            return false;

        Tile soil = Main.tile[point.X, point.Y];
        if (!soil.HasTile) return false;
        WoodKind kind = WoodlandTrees.Kind(soil.TileType);
        if (!Manages(kind) || (kind != WoodKind.Ash && point.Y >= Main.worldSurface))
            return false;

        // Tree growth also needs compatible neighbors. Never grass over bare dirt outside the area.
        for (int x = point.X - 2; x <= point.X + 2; x++)
        {
            Tile support = Main.tile[x, point.Y];
            WoodKind side = WoodlandTrees.Kind(support.TileType);
            if (side != kind && !(kind is WoodKind.Forest or WoodKind.Hallow &&
                side is WoodKind.Forest or WoodKind.Hallow)) return false;
            if (support.TileType == TileID.Dirt && (!Manages(WoodKind.Forest) ||
                !InForest(new Point16(x, point.Y)))) return false;
            if (!support.HasTile || support.IsActuated || support.IsHalfBlock || (int)support.Slope != 0) return false;
            for (int y = point.Y - 1; y >= point.Y - MinimumSaplingClearance; y--)
            {
                Tile tile = Main.tile[x, y];
                if (x == point.X && tile.LiquidAmount > 0) return false;
                if (tile.HasTile && !(y == point.Y - 1 && IsWeed(tile))) return false;
            }
        }

        if (rejectedPlantSiteSignatures.TryGetValue(point, out int signature))
        {
            if (signature == GetSaplingTerrainSignature(point)) return false;
            rejectedPlantSiteSignatures.Remove(point);
        }
        return true;
    }

    private static int GetSaplingTerrainSignature(Point16 point)
    {
        HashCode hash = new();
        for (int x = point.X - 2; x <= point.X + 2; x++)
        for (int y = point.Y - MinimumSaplingClearance; y <= point.Y; y++)
        {
            Tile tile = Main.tile[x, y];
            hash.Add(tile.HasTile);
            hash.Add(tile.TileType);
            hash.Add(tile.WallType);
            hash.Add(tile.LiquidAmount);
        }
        return hash.ToHashCode();
    }

    private bool PlantAcorn(Point16 point)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient || !HasAcorn() || !CanQueueSaplingAt(point))
            return false;

        int x = point.X, y = point.Y - 1;
        Tile soil = Main.tile[x, point.Y];
        for (int column = x - 2; column <= x + 2; column++)
        {
            if (Main.tile[column, point.Y].TileType == TileID.Dirt)
                WorldGen.SpreadGrass(column, point.Y, TileID.Dirt, TileID.Grass, repeat: false);
        }
        if (soil.TileType == TileID.Dirt)
        {
            if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, x, y, 5);
            rejectedPlantSiteSignatures[point] = GetSaplingTerrainSignature(point);
            return false;
        }
        Tile bottom = Main.tile[x, y];
        if (IsWeed(bottom)) WorldGen.KillTile(x, y, noItem: true);
        if (!bottom.HasTile)
        {
            // PlaceTile's sapling branch omits ash grass in this tML build. Use the
            // vanilla two-tile placement routine and frame it for the ash style.
            if (soil.TileType == TileID.AshGrass)
            {
                WorldGen.Place1x2(x, y, TileID.Saplings, 10);
                WorldGen.SquareTileFrame(x, y);
            }
            else WorldGen.PlaceTile(x, y, TileID.Saplings, mute: true);
        }
        if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, x, y, 5);
        Tile top = Main.tile[x, y - 1];
        if (!bottom.HasTile || bottom.TileType != TileID.Saplings || !top.HasTile || top.TileType != TileID.Saplings)
        {
            rejectedPlantSiteSignatures[point] = GetSaplingTerrainSignature(point);
            return false;
        }
        RemoveOne(ItemID.Acorn);
        SoundEngine.PlaySound(SoundID.Grass, NPC.Center);
        DebugChat(Text("Logs.Woodland.Planted", x, y));
        return true;
    }
}

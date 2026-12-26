using System;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace VeejaRobotAssistant.Content.Robots.Woodland;

public sealed partial class WoodlandSentinelRobot
{
    internal static void CheckTrees()
    {
        static void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("woodland: " + name);
        }
        NPC npc = Main.npc[15];
        npc.SetDefaults(ModContent.NPCType<WoodlandSentinelRobot>());
        var robot = (WoodlandSentinelRobot)npc.ModNPC;
        robot.OnSpawn(new EntitySource_Misc("test"));
        double surface = Main.worldSurface;
        Main.worldSurface = 550;
        static void Site(Point16 p, ushort ground)
        {
            for (int x = p.X - 5; x <= p.X + 5; x++)
            {
                for (int y = p.Y - 42; y <= p.Y; y++)
                    Main.tile[x, y].ClearEverything();
                Main.tile[x, p.Y + 1].ResetToType(TileID.Stone);
                Main.tile[x, p.Y].ResetToType(ground);
            }
        }

        (ushort Ground, WoodKind Kind, ushort Trunk, int Wood, int Style)[] cases =
        [
            (TileID.Grass, WoodKind.Forest, TileID.Trees, ItemID.Wood, 0),
            (TileID.Dirt, WoodKind.Forest, TileID.Trees, ItemID.Wood, 0),
            (TileID.HallowedGrass, WoodKind.Hallow, TileID.Trees, ItemID.Pearlwood, 5),
            (TileID.SnowBlock, WoodKind.Boreal, TileID.Trees, ItemID.BorealWood, 1),
            (TileID.Sand, WoodKind.Palm, TileID.PalmTree, ItemID.PalmWood, 6),
            (TileID.Pearlsand, WoodKind.Palm, TileID.PalmTree, ItemID.Pearlwood, 7),
            (TileID.Crimsand, WoodKind.Palm, TileID.PalmTree, ItemID.Shadewood, 8),
            (TileID.Ebonsand, WoodKind.Palm, TileID.PalmTree, ItemID.Ebonwood, 9),
            (TileID.JungleGrass, WoodKind.Mahogany, TileID.Trees, ItemID.RichMahogany, 2),
            (TileID.CorruptGrass, WoodKind.Ebon, TileID.Trees, ItemID.Ebonwood, 3),
            (TileID.CorruptJungleGrass, WoodKind.Ebon, TileID.Trees, ItemID.Ebonwood, 3),
            (TileID.CrimsonGrass, WoodKind.Shade, TileID.Trees, ItemID.Shadewood, 4),
            (TileID.CrimsonJungleGrass, WoodKind.Shade, TileID.Trees, ItemID.Shadewood, 4),
            (TileID.AshGrass, WoodKind.Ash, TileID.TreeAsh, ItemID.AshWood, 10)
        ];
        foreach (var c in cases)
        {
            Point16 point = new(920, c.Kind == WoodKind.Ash ? Main.UnderworldLayer + 30 : 480);
            robot.workCenter = point;
            Site(point, c.Ground);
            robot.inventory[0] = new Item(ItemID.Acorn, 2);
            robot.SetTree(c.Kind, false);
            Check(!robot.PlantAcorn(point), "disabled planting " + c.Ground);
            robot.SetTree(c.Kind, true);
            Check(robot.PlantAcorn(point), "place " + c.Ground);
            Tile bottom = Main.tile[point.X, point.Y - 1];
            Check(bottom.TileFrameX / 54 == c.Style, $"style {c.Ground} frame {bottom.TileFrameX}");
            Check(!robot.PlantAcorn(point) && robot.CountItem(ItemID.Acorn) == 1, "consume once");
            bool grown = false;
            for (int i = 0; i < 30 && !grown; i++)
                grown = WorldGen.AttemptToGrowTreeFromSapling(point.X, point.Y - 1, c.Kind == WoodKind.Ash);
            Check(grown && bottom.TileType == c.Trunk, "grow " + c.Ground);
            Main.tile[point.X, point.Y].ResetToType(c.Ground);
            Check(robot.TryGetTreeRoot(point, out int h) && h > 0, "tree " + c.Ground);
            Check(WoodlandTrees.Drop(c.Ground) == c.Wood && IsForestItem(new Item(c.Wood)), "pickup");
            robot.SetTree(c.Kind, false);
            Check(!robot.ChopTree(point) && bottom.HasTile, "stale chop");
            robot.SetTree(c.Kind, true);
            int WoodDrops() => Main.item.Where(i => i.active && i.type == c.Wood).Sum(i => i.stack);
            int before = WoodDrops();
            Check(robot.ChopTree(point) && !robot.ChopTree(point), "single chop " + c.Ground);
            Check(WoodDrops() > before, "natural drops " + c.Ground);
            int drop = Array.FindIndex(Main.item, item => item.active && item.type == c.Wood &&
                Math.Abs(item.Center.X / 16 - point.X) < 5);
            Check(drop >= 0, "local drop");
            Main.item[drop].Center = point.ToWorldCoordinates();
            int total = WoodDrops() + robot.CountItem(c.Wood);
            Check(robot.TryStorePickup(drop) && !robot.TryStorePickup(drop) &&
                WoodDrops() + robot.CountItem(c.Wood) == total, "pickup conservation " + c.Ground);
        }
        Point16 p = new(920, 480);
        robot.workCenter = p;
        foreach (ushort soil in new[] { TileID.Stone, TileID.Mud, TileID.IceBlock, TileID.Ash })
        {
            Site(p, soil);
            Check(!robot.PlantAcorn(p), "unsupported soil");
            Main.tile[p.X, p.Y - 1].ResetToType(TileID.Trees);
            Check(!robot.ChopTree(p), "unsupported tree");
        }
        Site(p, TileID.SnowBlock);
        Main.tile[p.X, p.Y - 1].ResetToType(TileID.PalmTree);
        Check(!robot.ChopTree(p), "wrong trunk");
        Main.tile[p.X, p.Y - 1].ResetToType(TileID.Trees);
        for (int i = 0; i < robot.inventory.Length; i++) robot.inventory[i] = new Item(ItemID.StoneBlock);
        Check(!robot.ChopTree(p), "full unrelated stacks");
        robot.inventory[1] = new Item(ItemID.BorealWood);
        Check(robot.TryGetTreeRoot(p, out _), "can stack");
        Check(!robot.CanQueueSaplingAt(new Point16(1, 1)) && !robot.ChopTree(new Point16(1, 1)), "edge");
        Site(p, TileID.Grass);
        Main.tile[p.X, p.Y - 1].ResetToType(TileID.Trees);
        for (int y = p.Y - 1; y >= p.Y - 6; y--) Main.tile[p.X + 1, y].ResetToType(TileID.Trees);
        Main.tile[p.X + 1, p.Y].ResetToType(TileID.SnowBlock);
        robot.inventory[1].TurnToAir();
        robot.SetTree(WoodKind.Boreal, false);
        Check(!robot.TryGetTreeRoot(p, out _), "disabled main trunk protected from side chop");
        Site(p, TileID.Sand);
        robot.inventory[0] = new Item(ItemID.Acorn, 2);
        Main.tile[p.X, p.Y - 9].ResetToType(TileID.Stone);
        Check(!robot.PlantAcorn(p) && robot.CountItem(ItemID.Acorn) == 2, "clearance");
        Site(p, TileID.Dirt);
        robot.workCenter = new Point16(p.X - robot.WorkAreaRadius, p.Y);
        Check(!robot.PlantAcorn(p) && Main.tile[p.X + 1, p.Y].TileType == TileID.Dirt, "area edge");
        var save = new TagCompound();
        robot.SaveData(save);
        save.Remove(WoodlandTrees.SaveKey);
        robot.LoadData(save);
        Check(robot.TreeMask == 3, "legacy mask");
        Main.worldSurface = surface;
        Console.WriteLine("checked 14 woodland soils, eight woods, planting, toggles, storage and legacy saves");
    }
}

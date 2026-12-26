// Drives the deployed NPC and vanilla item physics, without calling individual job handlers.
using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant.Content.Robots.Woodland;

public sealed partial class WoodlandSentinelRobot
{
    internal static void CheckAutomation()
    {
        double surface = Main.worldSurface;
        try
        {
            Main.worldSurface = 550;
            (ushort soil, int wood, int style)[] cases =
            [
                (TileID.Grass, ItemID.Wood, 0),
                (TileID.HallowedGrass, ItemID.Pearlwood, 5),
                (TileID.SnowBlock, ItemID.BorealWood, 1),
                (TileID.Sand, ItemID.PalmWood, 6),
                (TileID.JungleGrass, ItemID.RichMahogany, 2),
                (TileID.CorruptGrass, ItemID.Ebonwood, 3),
                (TileID.CrimsonGrass, ItemID.Shadewood, 4),
                (TileID.AshGrass, ItemID.AshWood, 10)
            ];
            for (int i = 0; i < cases.Length; i++)
            {
                var (soil, wood, style) = cases[i];
                CheckGrove(1200 + i * 70, soil == TileID.AshGrass ? Main.UnderworldLayer + 30 : 420,
                    soil, wood, style);
            }
        }
        finally { Main.worldSurface = surface; }
    }

    private static void CheckGrove(int x, int y, ushort soil, int wood, int style)
    {
        void Require(bool ok, string detail)
        {
            if (!ok) throw new Exception($"automated grove {soil}: {detail}");
        }
        // One plantable site, a stone floor to catch drops, and an approach from eight tiles away.
        for (int col = x - 30; col <= x + 30; col++)
        {
            for (int row = y - 50; row < y; row++) Main.tile[col, row].ClearEverything();
            Main.tile[col, y].ResetToType(Math.Abs(x - col) <= 2 ? soil : TileID.Stone);
            Main.tile[col, y + 1].ResetToType(TileID.Stone);
        }
        // A grounded player can deploy between navigation nodes, with the chassis flush against the floor.
        var player = new Player { active = true, whoAmI = 0, Bottom = new Vector2((x - 8) * 16 + 8, y * 16) };
        player.inventory[0] = new Item(ModContent.ItemType<WoodlandSentinelRemote>());
        ((WoodlandSentinelRemote)player.inventory[0].ModItem).Deploy(player);
        var npc = Main.npc.Single(n => n.active && n.ModNPC is WoodlandSentinelRobot &&
            Math.Abs(n.Center.X - player.Center.X) < 32);
        var bot = (WoodlandSentinelRobot)npc.ModNPC;
        Require(player.inventory[0].IsAir && bot.AutomationEnabled, "deployment");
        bot.InventoryItems[0] = new Item(ItemID.Acorn, 2);
        Tile bottom = Main.tile[x, y - 1];
        bool Sapling() => bottom.HasTile && bottom.TileType == TileID.Saplings && bottom.TileFrameX / 54 == style;
        int ticks = 0;
        void Step()
        {
            ticks++;
            npc.UpdateNPC(npc.whoAmI);
            Require(npc.active && bot.AutomationEnabled, $"worker stopped at tick {ticks}");
            for (int j = 0; j < Main.maxItems; j++)
            {
                Item drop = Main.item[j];
                if (drop.active && Math.Abs(drop.Center.X - x * 16) < 30 * 16) drop.UpdateItem(j);
            }
        }
        while (!Sapling() && ticks < 1800) Step();
        Require(Sapling() && bot.CountItem(ItemID.Acorn) == 1, $"initial planting at {npc.Center} job={bot.ActiveJobPosition}");
        int planted = ticks;
        // Advance only the natural growth event. Scanning, motion, cutting and pickup run normally.
        bool grown = false;
        for (int i = 0; i < 40 && !grown; i++)
            grown = WorldGen.AttemptToGrowTreeFromSapling(x, y - 1, soil == TileID.AshGrass);
        Require(grown && !Sapling(), "vanilla growth");
        while (bottom.HasTile && ticks - planted < 1800) Step();
        Require(!bottom.HasTile, $"automatic cutting at {npc.Center} job={bot.ActiveJobPosition}");
        int cut = ticks;
        while ((!Sapling() || bot.CountItem(wood) == 0) && ticks - cut < 2400) Step();
        Require(Sapling() && bot.CountItem(wood) > 0, $"replant={Sapling()} stored={bot.CountItem(wood)} pos={npc.Center}");
        Console.WriteLine($"GROVE {Lang.GetItemNameValue(wood)}: planted={planted} cut={cut} replanted+stored={ticks} wood={bot.CountItem(wood)}");
        ModContent.GetInstance<RobotRegistry>().Forget(bot.DeploymentId);
        npc.active = false;
    }
}

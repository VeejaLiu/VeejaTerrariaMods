using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace VeejaRobotAssistant.Content.Robots.Combat;

public sealed partial class CombatSentinel
{
    internal static void CheckPatrol()
    {
        int mode = Main.netMode;
        NPC npc = Main.npc[9];
        try
        {
            Main.netMode = NetmodeID.SinglePlayer;
            Vector2 home = new(16000, 6400);
            foreach (int tiles in new[] { 6, 18, 24, 25, 26, 30, 40 })
            {
                npc.SetDefaults(ModContent.NPCType<CombatSentinel>());
                npc.active = true;
                var robot = (CombatSentinel)npc.ModNPC;
                robot.Deploy(new CombatLoadout { Mode = CombatMode.Patrol, PatrolTiles = tiles }, home);
                int turns = 0;
                for (int frame = 0; frame < tiles * 80; frame++)
                {
                    int direction = robot.patrol;
                    robot.AI();
                    npc.position += npc.velocity;
                    if (direction == robot.patrol) continue;
                    if ((npc.Center.X - home.X) * direction < tiles * 16 - 25)
                        throw new Exception($"patrol {tiles}: premature turn");
                    turns++;
                }
                if (turns < 3) throw new Exception($"patrol {tiles}: only {turns} turns");
                Console.WriteLine($"checked patrol {tiles}: {turns} turns");
            }

            var ai = (CombatSentinel)npc.ModNPC;
            foreach (int side in new[] { 1, -1 })
            {
                ai.patrol = side;
                npc.Center = home + new Vector2(side * 25 * 16, 0);
                npc.velocity = side * Vector2.UnitX;
                var source = new EntitySource_Loot(new NPC { friendly = false });
                Item drop = Main.item[Item.NewItem(source, npc.Hitbox, ItemID.Gel, noBroadcast: true)];
                drop.Center = npc.Center + new Vector2(0, 320);
                drop.velocity = Vector2.Zero;
                var hook = ModContent.GetInstance<CombatLoot>();
                float minX = 400;
                bool pursued = false;
                for (ulong i = 0; i < 350; i++)
                {
                    ulong now = Main.GameUpdateCount + (side == 1 ? 200UL : 600UL) + i;
                    if (ai.SweepLoot(Main.player[0], home, false, now))
                        pursued = true;
                    else
                        ai.Move(Main.player[0], home, null);
                    npc.position += npc.velocity;
                    minX = Math.Min(minX, side * (npc.Center.X - home.X));
                    if (!drop.active) continue;
                    hook.UpdateDrop(drop, now);
                    drop.position += drop.velocity;
                }
                if (!pursued || drop.active || minX < 380 || ai.patrol != -side)
                    throw new Exception($"patrol after loot: drop active={drop.active}, nearest center={minX}, direction={ai.patrol}");
            }
            Console.WriteLine("checked patrol resumes after loot");

            // A target can disappear while the sentinel is off the route.
            ai.patrol = 1;
            npc.Center = home + new Vector2(400, 96);
            npc.velocity = Vector2.Zero;
            ai.returning = true;
            ai.Kit.PatrolTiles = 18;
            for (ulong i = 0; i < 180; i++)
            {
                if (!ai.SweepLoot(Main.player[0], home, false, Main.GameUpdateCount + 1100 + i))
                    break;
                npc.position += npc.velocity;
            }
            if (ai.returning || Vector2.Distance(npc.Center, home + new Vector2(288, 0)) > 4)
                throw new Exception("patrol did not rejoin the shortened route");

            ai.Kit.PatrolTiles = 40;
            ai.patrol = -1;
            Vector2 edgeHome = new(400, home.Y);
            npc.Center = edgeHome;
            npc.velocity = Vector2.Zero;
            for (int i = 0; i < 480; i++)
            {
                ai.Move(Main.player[0], edgeHome, null);
                npc.position += npc.velocity;
            }
            if (ai.patrol != 1 || npc.Center.X < 200)
                throw new Exception($"patrol stuck at world edge: {npc.Center.X}");
            Console.WriteLine("checked shortened patrol and world edge");
        }
        finally
        {
            npc.active = false;
            Main.netMode = mode;
        }
    }
}

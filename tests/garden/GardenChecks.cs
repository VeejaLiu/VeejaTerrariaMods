using System;
using VeejaRobotAssistant.Content.Robots.Shared;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace VeejaRobotAssistant.Content.Robots.Garden;

public sealed partial class GardenSentinelRobot
{
    internal static void CheckSeeds()
    {
        static void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("garden: " + name);
        }
        var stats = new WorkMeter();
        stats.Advance(WorkState.Idle);
        stats.Advance(WorkState.Busy);
        stats.Record(true);
        for (int i = 0; i < 3598; i++) stats.Advance(WorkState.Paused);
        Check(stats.IdleTicks == 1 && stats.Plants == 1, "rolling window includes oldest tick");
        stats.Advance(WorkState.Busy);
        Check(stats.IdleTicks == 0 && stats.Plants == 1, "expire idle");
        stats.Advance(WorkState.Busy);
        Check(stats.Plants == 0, "expire planting");
        NPC n = Main.npc[10];
        n.SetDefaults(ModContent.NPCType<GardenSentinelRobot>());
        var r = (GardenSentinelRobot)n.ModNPC;
        r.OnSpawn(new EntitySource_Misc("test"));
        foreach (var (level, duration) in new[] { (1, 48), (2, 36), (3, 24), (4, 18) })
        {
            r.Work.Level = level;
            r.BeginWorkAnimation(RobotWorkAnimation.Harvest);
            for (int tick = 0; tick < duration; tick++)
                Check((r.AdvanceWorkAnimation() == RobotAnimation.WorkDuration - 1) == (tick == duration - 1), "work timing");
            r.ResetWorkAnimation();
        }
        r.Work.Level = 1;
        r.workCenter = new Point16(800, 500);
        Point16 a = new(800, 500), b = new(801, 500);
        for (int i = 0; i < 10; i++)
        {
            int x = 796 + i;
            Main.tile[x, 500].ResetToType(TileID.PlanterBox);
            if (x == 800 || x == 801) continue;
            Tile plant = Main.tile[x, 499];
            plant.ResetToType(TileID.ImmatureHerbs);
            plant.TileFrameX = (short)(18 * (i < 4 ? i : i == 9 ? 0 : i - 2));
        }
        r.inventory[0] = new Item(ItemID.DaybloomSeeds);
        r.inventory[1] = new Item(ItemID.MoonglowSeeds);
        Check(r.SelectHerb(a)?.PlantStyle == 1, "seven species, two seed types");
        r.SetReplantInPlace(true);
        r.pendingStyles[a] = 2;
        Check(r.JobPriority(new FarmJob(JobType.Pickup, b)) > r.JobPriority(new FarmJob(JobType.Plant, a)) &&
            r.JobPriority(new FarmJob(JobType.Plant, a)) > r.JobPriority(new FarmJob(JobType.Plant, b)),
            "pickup, reserved, ordinary priority");
        Check(!r.CanPlant(a) && r.SelectHerb(b)?.PlantStyle == 1, "wait for matching seed");
        r.inventory[0] = new Item(ItemID.BlinkrootSeeds);
        r.inventory[1].TurnToAir();
        Check(r.SelectHerb(a)?.PlantStyle == 2 && !r.CanPlant(b) && r.SelectHerb(b) == null, "last seed protected");
        r.inventory[0].stack = 2;
        Check(r.CanPlant(b), "spare seed usable");
        r.pendingStyles[new Point16(802, 500)] = 2;
        Check(!r.CanPlant(b), "one seed per reservation");
        r.SetReplantInPlace(false);
        Main.tile[805, 499].ClearEverything();
        Main.dayTime = true;
        Tile last = Main.tile[796, 499];
        last.ResetToType(TileID.BloomingHerbs);
        Point16 point = new(796, 499), pot = new(796, 500);
        for (int i = 0; i < r.inventory.Length; i++) r.inventory[i] = new Item(ItemID.StoneBlock);
        r.inventory[0].TurnToAir();
        Check(!r.TryHarvest(point) && last.HasTile, "one slot cannot hold two products");
        r.inventory[1].TurnToAir();
        Check(r.TryHarvest(point) && !last.HasTile, "harvest");
        Check(r.pendingStyles.TryGetValue(pot, out int style) && style == 0, $"last plant protected base={Main.tile[796,500].HasTile} count={r.PlantCounts()[0]} style={style}");
        Check(r.CountItem(ItemID.Daybloom) > 0 && r.CountItem(ItemID.DaybloomSeeds) > 0, "collect both products");
        var save = new TagCompound();
        r.SaveData(save);
        r.pendingStyles.Clear();
        r.LoadData(save);
        Check(r.pendingStyles.ContainsKey(pot), "reload balanced reservation");
        int seeds = r.CountItem(ItemID.DaybloomSeeds);
        Check(r.TryPlant(pot) && !r.pendingStyles.ContainsKey(pot) && last.TileFrameX == 0 &&
            r.CountItem(ItemID.DaybloomSeeds) == seeds - 1, "replant once");
        // Leave enough room for a second harvest so capacity cannot mask a stage check.
        r.inventory[2].TurnToAir();
        r.inventory[3].TurnToAir();
        Check(last.TileType == TileID.ImmatureHerbs && !r.TryHarvest(point) && last.HasTile &&
            r.CountItem(ItemID.DaybloomSeeds) == seeds - 1, "stale harvest must spare replanted daytime Daybloom");
        r.SetReplantInPlace(true);
        Point16 clay = new(792, 500);
        Main.tile[792, 501].ResetToType(TileID.Stone);
        WorldGen.PlaceTile(792, 500, TileID.ClayPot, mute: true, forced: true);
        Check(IsEmptyPlanter(clay), "supported clay pot");
        WorldGen.PlaceAlch(792, 499, 0);
        Tile bloom = Main.tile[792, 499];
        bloom.TileType = TileID.BloomingHerbs;
        Check(r.TryHarvest(new Point16(792, 499)) && r.pendingStyles.ContainsKey(clay) && r.TryPlant(clay),
            "clay pot harvest and matching replant");
        Console.WriteLine("checked mixed herb beds, reserved seeds, storage, harvest, reload and replant");
        r.CheckSeedlings();
        // A job on the half-length upper row interrupted a long idle rest.
        r.workCenter = new Point16(900, 400);
        for (int x = 880; x <= 920; x++)
        {
            Main.tile[x, 403].ResetToType(TileID.PlanterBox);
            if (x >= 900) Main.tile[x, 397].ResetToType(TileID.PlanterBox);
        }
        n.Center = new Microsoft.Xna.Framework.Vector2(904 * 16, 395 * 16);
        r.idleResting = true;
        r.idleBehaviorTimer = 900;
        void Idle(int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                n.velocity = default;
                r.IdlePatrol();
                n.position += n.velocity;
                Check(!Collision.SolidCollision(n.position, n.width, n.height), "idle collision");
            }
        }
        Idle(120);
        Check(n.Center.Y == 401 * 16, "return to lower planter while resting");
        Player nearby = Main.player[0];
        nearby.active = true;
        nearby.dead = false;
        nearby.velocity = default;
        nearby.Center = new Microsoft.Xna.Framework.Vector2(896 * 16, 403 * 16 - 21);
        n.Center = new Microsoft.Xna.Framework.Vector2(904 * 16, 395 * 16);
        Idle(200);
        Check(nearby.WithinRange(n.Center, 56) && n.velocity == default, "hover within interaction range");
        nearby.active = false;
        Check(r.IdleFlight.FlyTo(n, new Microsoft.Xna.Framework.Vector2(904 * 16, 396 * 16), r.TravelSpeed) &&
            n.velocity.Y < 0, "upper row still accessible");
        Console.WriteLine("checked two-row idle descent, player greeting and upper row access");
        n.active = false;
    }

    private void CheckSeedlings()
    {
        Point16 pot = new(1030, 500), point = new(1030, 499);
        workCenter = pot;
        NPC.Center = point.ToWorldCoordinates();
        Main.tile[pot.X, pot.Y].ResetToType(TileID.PlanterBox);
        Tile plant = Main.tile[point.X, point.Y];
        jobs.Clear();
        pendingStyles.Clear();
        foreach (Item item in inventory) item.TurnToAir();
        void Require(bool ok, string detail)
        {
            if (!ok) throw new Exception($"garden seedlings: {detail}, type={plant.TileType} frame={plant.TileFrameX}");
        }

        foreach (bool original in new[] { false, true })
        foreach (HerbDefinition herb in Herbs)
        {
            SetReplantInPlace(original);
            plant.ClearEverything();
            inventory[0] = new Item(herb.SeedType, 3);
            Require(TryPlant(pot) && plant.TileType == TileID.ImmatureHerbs, "plant");
            for (int scan = 0; scan < 3; scan++)
            {
                DiscoverJobs();
                Require(jobs.Count == 0 && !TryHarvest(point) && !TryClearWeed(pot) && !TryPlant(pot) &&
                    plant.HasTile && plant.TileType == TileID.ImmatureHerbs && CountItem(herb.SeedType) == 2 &&
                    CountItem(herb.ProductType) == 0, "repeat scan or stale action");
            }
        }
        Console.WriteLine("checked three scans of all seven seedlings under both planting policies");

        // Another worker may have replanted between discovery and the first swing.
        plant.TileFrameX = 0;
        plant.TileType = TileID.BloomingHerbs;
        DiscoverJobs();
        Require(jobs.Count == 1 && jobs[0].Type == JobType.Harvest, "queue harvest");
        FarmJob harvest = jobs[0];
        jobs.Clear();
        plant.TileType = TileID.ImmatureHerbs;
        currentJob = harvest;
        ExecuteJob(harvest);
        Require(!currentJob.HasValue && plant.HasTile, "cancel stale harvest before swinging");
        plant.TileType = TileID.BloomingHerbs;
        currentJob = harvest;
        ExecuteJob(harvest);
        Require(currentJob.HasValue, "start a valid harvest");
        plant.TileType = TileID.ImmatureHerbs;
        ExecuteJob(harvest);
        Require(!currentJob.HasValue && plant.HasTile, "cancel if replaced during swing");
        plant.TileFrameX = (short)(18 * Herbs.Length);
        DiscoverJobs();
        Require(jobs.Count == 0 && !TryClearWeed(pot) && plant.HasTile, "preserve unknown seedling");
        plant.TileType = TileID.BloomingHerbs;
        Require(!TryHarvest(point) && !TryClearWeed(pot) && plant.HasTile, "preserve unknown bloom");
        plant.ResetToType(TileID.Plants);
        Require(TryClearWeed(pot) && !plant.HasTile, "clear genuine foliage");
        jobs.Clear();
        plant.ResetToType(TileID.MatureHerbs);
        plant.TileFrameX = 0;
        Main.dayTime = false;
        Require(!TryHarvest(point) && plant.HasTile, "wait for daytime before harvesting Daybloom");
        Main.dayTime = true;
        inventory[0] = new Item(ItemID.DaybloomSeeds, 3);
        void Complete(FarmJob task)
        {
            currentJob = task;
            for (int i = 0; i < 120 && currentJob.HasValue; i++) ExecuteJob(task);
            Require(!currentJob.HasValue, "finish action");
        }
        // Both server NPCs have already started a swing at the same plant.
        var otherNpc = new NPC();
        otherNpc.SetDefaults(ModContent.NPCType<GardenSentinelRobot>());
        otherNpc.Center = NPC.Center;
        var other = (GardenSentinelRobot)otherNpc.ModNPC;
        other.OnSpawn(new EntitySource_Misc("shared planter"));
        other.workCenter = pot;
        other.inventory[0] = new Item(ItemID.DaybloomSeeds, 3);
        other.DiscoverJobs();
        Require(other.jobs.Count == 1 && other.jobs[0].Type == JobType.Harvest, "second harvest queued");
        other.currentJob = other.jobs[0];
        other.jobs.Clear();
        other.ExecuteJob(harvest);
        Require(other.currentJob.HasValue, "second swing started");
        other.DiscoverJobs();
        Require(other.jobs.Count == 0, "busy rescan cannot duplicate active job");
        Complete(harvest);
        other.NPC.netUpdate = false;
        other.ExecuteJob(harvest);
        Require(!other.currentJob.HasValue && other.NPC.netUpdate && other.CountItem(ItemID.Daybloom) == 0,
            "other worker cancels and syncs without duplicating the harvest");
        other.DiscoverJobs();
        Require(other.jobs.Count == 1 && other.jobs[0].Type == JobType.Plant, "second planting queued");
        Require(!plant.HasTile && jobs.Count == 1 && jobs[0].Type == JobType.Plant &&
            CountItem(ItemID.Daybloom) == 1, "one mature harvest");
        int seeds = CountItem(ItemID.DaybloomSeeds);
        FarmJob replant = jobs[0];
        jobs.Clear();
        Complete(replant);
        other.currentJob = other.jobs[0];
        other.jobs.Clear();
        other.ExecuteJob(replant);
        for (int i = 0; i < 3; i++) other.DiscoverJobs();
        Require(!other.currentJob.HasValue && other.jobs.Count == 0 && other.CountItem(ItemID.DaybloomSeeds) == 3 &&
            other.CountItem(ItemID.Daybloom) == 0 && !other.TryHarvest(point), "second worker spares seedling");
        for (int i = 0; i < 3; i++) DiscoverJobs();
        Require(plant.HasTile && plant.TileType == TileID.ImmatureHerbs && jobs.Count == 0 &&
            CountItem(ItemID.DaybloomSeeds) == seeds - 1 && CountItem(ItemID.Daybloom) == 1,
            "one replant and no repeat harvest");
        Console.WriteLine("checked stale swings, unrecognized herb styles and weed cleanup");
    }
}

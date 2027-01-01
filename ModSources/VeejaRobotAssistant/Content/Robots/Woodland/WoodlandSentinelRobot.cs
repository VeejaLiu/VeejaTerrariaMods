using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using VeejaRobotAssistant.Common;
using VeejaRobotAssistant.Common.Navigation;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant.Content.Robots.Woodland;

public sealed partial class WoodlandSentinelRobot : StorageRobotBase<WoodlandSentinelRobot.Job>
{
    private const int MinimumSaplingClearance = 9;
    private const int MaximumTreeTrunkSearchHeight = 60;
    private readonly GardenNavigator flight = new();
    private ulong mapExpiry;
    // Allow a full crossing plus a climb and descent before the normal work timeout.
    protected override int JobTimeoutTicks => 1200 + (int)(32f * (WorkRadius + WorkHeight) / TravelSpeed);
    protected override bool UsesWorkCycle => true;
    protected override bool Flies => true;
    public override bool? CanFallThroughPlatforms() => true;

    [System.Diagnostics.Conditional("VEEJA_DEV")]
    private void LogBlocked(string context, Vector2 target)
    {
#if VEEJA_DEV
        if (ModContent.GetInstance<Common.Configs.RobotAssistantClientConfig>().Developer.MiningLogging)
            Log($"{context} {flight.Diagnose(NPC, target)}");
#endif
    }

    private void MapForest()
    {
        flight.Map(NPC, new Point(workCenter.X, workCenter.Y), WorkRadius, WorkHeight);
        mapExpiry = Main.GameUpdateCount + 45;
    }

    // Jobs store the soil coordinate. Approach the trunk or sapling above it.
    private static Vector2 WorkTarget(Point16 soil) => soil.ToWorldCoordinates() - new Vector2(0, 16);
    private bool Accessible(Vector2 target) =>
        GardenNavigator.InReach(NPC.Center, target) || flight.TryStand(target, out _);

    public enum JobType : byte { ChopTree, PlantAcorn = 2, Pickup = 3 }

    public readonly record struct Job(JobType Type, Point16 Position, int ItemIndex = -1) : ISentinelJob
    {
        public bool IsPickup => Type == JobType.Pickup;
        public byte TypeByte => (byte)Type;
    }

    // A failed placement is skipped only while its surrounding terrain is unchanged. Players
    // can clear an obstruction or reshape soil, which automatically makes the site eligible
    // for the next scan instead of being permanently blacklisted.
    private readonly Dictionary<Point16, int> rejectedPlantSiteSignatures = new();
    protected override bool IsWoodlandArt => true;

    protected override int DefaultWorkRadius => RobotConfig.WoodlandWorkRadius;
    protected override int DefaultWorkAreaHeight => 10;
    protected override string CenterTagKey => "forestCenter";
    protected override string ErrorLogName => "Woodland Sentinel";
    protected override string LogKeyPrefix => "Logs.Woodland";

    public override void SetDefaults()
    {
        NPC.width = 28;
        NPC.height = 30;
        NPC.aiStyle = -1;
        NPC.noGravity = true;
        NPC.damage = 0;
        NPC.defense = 14;
        NPC.lifeMax = 300;
        NPC.knockBackResist = 0.35f;
        NPC.friendly = true;
        NPC.HitSound = SoundID.NPCHit4;
        NPC.DeathSound = SoundID.NPCDeath14;
        NPCID.Sets.NoTownNPCHappiness[Type] = true;
    }

    protected override void LogDeployed()
    {
        Log(Text("Logs.Woodland.Deployed", workCenter.X, workCenter.Y));
        DebugChat(Text("Logs.Woodland.Deployed", workCenter.X, workCenter.Y));
    }

    protected override void DiscoverJobs()
    {
        MapForest();
        int trees = 0, blockedTrees = 0;
        int added = 0;
        Log(Text("Logs.Woodland.ScanStarted", workCenter.X, workCenter.Y, CountItem(ItemID.Acorn)));
        DebugChat(Text("Logs.Woodland.ScanStarted", workCenter.X, workCenter.Y, CountItem(ItemID.Acorn)));
        for (int x = workCenter.X - WorkRadius; x <= workCenter.X + WorkRadius; x++)
        for (int y = workCenter.Y - WorkHeight; y <= workCenter.Y + WorkHeight; y++)
        {
            Point16 point = new(x, y);
            if (TryGetTreeRoot(point, out int height))
            {
                trees++;
                if (!Accessible(WorkTarget(point)))
                {
                    blockedTrees++;
                    if (blockedTrees <= 3)
                        LogBlocked($"tree-blocked soil={x},{y} height={height}", WorkTarget(point));
                    continue;
                }
                if (!HasJob(JobType.ChopTree, point))
                {
                    jobs.Add(new Job(JobType.ChopTree, point));
                    added++;
                    if (DebugLogging)
                        Log($"Queued tree at {x},{y}; height={height}.");
                }
            }
        }

        // Pick up wood and acorns before planting. This gives freshly felled drops a chance to
        // become the next seed supply instead of making the robot walk through a long plant list.
        for (int i = 0; i < Main.maxItems; i++)
        {
            Item item = Main.item[i];
            if (!IsValidPickupIndex(i) || !CanStore(item) || HasPickup(i) || !Accessible(item.Center))
                continue;
            jobs.Add(new Job(JobType.Pickup, item.Center.ToTileCoordinates16(), i));
            added++;
            if (DebugLogging)
                Log($"Queued pickup #{i}: {item.stack}x {Lang.GetItemNameValue(item.type)} at {item.Center.ToTileCoordinates().X},{item.Center.ToTileCoordinates().Y}.");
        }

        if (blockedTrees > 0 && waitReason == WorkState.Idle) waitReason = WorkState.Blocked;
        else if (waitReason == WorkState.Idle && !HasAcorn() && trees == 0 && ForestTiles().Any(CanQueueSaplingAt)) waitReason = WorkState.Supplies;
        int plantingSites = 0, blockedSites = 0;
        if (HasAcorn())
        {
            // Do not queue thousands of bare tiles when the robot only owns a handful of acorns.
            // A later idle scan fills the next batch after pickups or new seed stock arrive.
            int plantingBudget = CountItem(ItemID.Acorn) - jobs.Count(job => job.Type == JobType.PlantAcorn);
            if (currentJob is { Type: JobType.PlantAcorn }) plantingBudget--;
            foreach (Point16 point in ForestTiles())
            {
                if (plantingBudget <= 0)
                    break;
                if (!CanQueueSaplingAt(point) || HasJob(JobType.PlantAcorn, point))
                    continue;
                if (!Accessible(WorkTarget(point)))
                {
                    if (waitReason == WorkState.Idle) waitReason = WorkState.Blocked;
                    if (++blockedSites == 1) LogBlocked($"plant-blocked soil={point.X},{point.Y}", WorkTarget(point));
                    continue;
                }

                jobs.Add(new Job(JobType.PlantAcorn, point));
                plantingSites++;
                added++;
                plantingBudget--;
            }
            if (DebugLogging)
                Log($"Reforestation scan found {plantingSites} open site(s) for acorns.");
        }

        Log($"scan trees={trees} blocked={blockedTrees} added={added} queued={jobs.Count} " +
            $"plant={plantingSites} plantBlocked={blockedSites} acorns={CountItem(ItemID.Acorn)} " +
            $"bounds={workCenter.X - WorkRadius},{workCenter.Y - WorkHeight}..{workCenter.X + WorkRadius},{workCenter.Y + WorkHeight}");
        if (added > 0)
        {
            idleResting = false;
            DebugChat(Text("Logs.Woodland.ScanFound", added, trees, jobs.Count));
            NPC.netUpdate = true;
        }
        else
        {
            DebugChat(Text("Logs.Woodland.ScanIdle", trees));
        }
    }

    private IEnumerable<Point16> ForestTiles()
    {
        for (int x = workCenter.X - WorkRadius; x <= workCenter.X + WorkRadius; x++)
        for (int y = workCenter.Y - WorkHeight; y <= workCenter.Y + WorkHeight; y++)
            yield return new Point16(x, y);
    }

    // 先完成伐木，近处掉落物仍会自动吸取。Avoid chasing airborne drops ahead of standing trees.
    protected override int JobPriority(Job job) => job.Type == JobType.ChopTree ? 2 : job.IsPickup ? 1 : 0;

    protected override void LogJobSelected(Job job)
    {
        Log($"Selected {job.Type} at {job.Position.X},{job.Position.Y}; {jobs.Count} queued.");
        DebugChat(Text("Logs.Woodland.Selected", DescribeJob(job), jobs.Count));
    }

    protected override string JobFinishedMessage(Job job, bool completed)
    {
        return completed
            ? $"Completed {job.Type} at {job.Position.X},{job.Position.Y}."
            : $"Discarded changed {job.Type} at {job.Position.X},{job.Position.Y}.";
    }

    protected override void ExecuteJob(Job job)
    {
        if (job.IsPickup && !IsValidPickupIndex(job.ItemIndex))
        {
            FinishJob(job, false);
            return;
        }

        Vector2 target = job.IsPickup ? Main.item[job.ItemIndex].Center : WorkTarget(job.Position);
        if (!GardenNavigator.InReach(NPC.Center, target))
        {
            bool refreshed = Main.GameUpdateCount >= mapExpiry;
            if (refreshed) MapForest();
            if (flight.FlyTo(NPC, target, TravelSpeed)) return;
            if (!refreshed)
            {
                MapForest();
                if (flight.FlyTo(NPC, target, TravelSpeed)) return;
            }
            LogBlocked($"job-blocked job={DescribeJob(job)}", target);
            FinishJob(job, false);
            return;
        }
        NPC.velocity = Vector2.Zero;
        if (job.IsPickup)
        {
            AnimatePickup(job);
            return;
        }

        if (job.Type == JobType.ChopTree)
        {
            AnimateChop(job);
            return;
        }

        bool completed = job.Type == JobType.PlantAcorn && PlantAcorn(job.Position);
        if (completed) Work.Record(true);
        FinishJob(job, completed);
    }

    private void AnimateChop(Job job)
    {
        if (!TryGetTreeRoot(job.Position, out _))
        {
            FinishJob(job, false);
            return;
        }

        if (BeginWorkAnimation(RobotWorkAnimation.Chop))
        {
            NPC.direction = NPC.spriteDirection = NPC.Center.X <= job.Position.ToWorldCoordinates().X ? 1 : -1;
            Log($"Reached tree at {job.Position.X},{job.Position.Y}; beginning axe animation.");
            DebugChat(Text("Logs.Woodland.Cutting", job.Position.X, job.Position.Y));
        }

        NPC.velocity.X = 0f;
        int previous = WorkAnimationTick;
        int tick = AdvanceWorkAnimation();
        // Let clients correct their presentation clock at each authored impact.
        for (int cue = previous + 1; cue <= tick; cue++)
            if (RobotAnimation.IsChopImpact(cue)) NPC.netUpdate = true;
        if (tick < RobotAnimation.WorkDuration - 1)
            return;

        bool completed = ChopTree(job.Position);
        if (completed)
        {
            Work.Record(false);
            // 等掉落物离开树冠后补扫。Leave a short settling window before pickup.
            scanTimer = Math.Max(scanTimer, JobScanFrames - 30);
        }
        FinishJob(job, completed);
    }

    protected override void OnPickupAnimationStarted(int itemIndex)
    {
        DebugChat(Text("Logs.Woodland.Collecting", Lang.GetItemNameValue(Main.item[itemIndex].type)));
    }

    private bool ChopTree(Point16 root)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient || !TryGetTreeRoot(root, out int height))
            return false;
        for (int i = 0; i < 10; i++)
            Dust.NewDust(root.ToWorldCoordinates(), 16, 16, DustID.WoodFurniture);
        // Break the lower trunk tile through vanilla tile logic. Vanilla propagates a normal tree
        // break and spawns its usual wood/acorn drops, which then enter the pickup queue.
        WorldGen.KillTile(root.X, root.Y - 1);
        if (Main.netMode == NetmodeID.Server)
        {
            int left = Math.Max(1, root.X - 4);
            int top = Math.Max(1, root.Y - height - 3);
            NetMessage.SendTileSquare(-1, left, top, Math.Min(9, Main.maxTilesX - left - 1), root.Y - top + 1);
        }
        bool felled = !Framing.GetTileSafely(root.X, root.Y - 1).HasTile;
        if (felled)
        {
            Log($"Tree fell at {root.X},{root.Y}; waiting for its drops to settle before pickup.");
        }
        return felled;
    }

    protected override bool TryStorePickup(int index)
    {
        if (!IsValidPickupIndex(index) || !CanStore(Main.item[index]))
            return false;
        Item item = Main.item[index];
        string name = Lang.GetItemNameValue(item.type);
        int stack = StoreWorldItem(index);
        if (stack == 0) return false;
        Log($"Picked up {stack}x {name}.");
        DebugChat(Text("Logs.Woodland.PickedUp", stack, name));
        return true;
    }

    protected override bool IsValidPickupIndex(int index) => index >= 0 && index < Main.maxItems && Main.item[index].active && !Main.item[index].IsAir
        && IsForestItem(Main.item[index]) && IsWithinPickupRange(Main.item[index].Center.ToTileCoordinates());
    private bool InForest(Point16 point) => point.X >= workCenter.X - WorkRadius && point.X <= workCenter.X + WorkRadius && point.Y >= workCenter.Y - WorkHeight && point.Y <= workCenter.Y + WorkHeight;
    private bool IsWithinPickupRange(Point point) => point.X >= workCenter.X - WorkRadius - PickupRangeMargin
        && point.X <= workCenter.X + WorkRadius + PickupRangeMargin
        && point.Y >= workCenter.Y - WorkHeight - PickupRangeMargin
        && point.Y <= workCenter.Y + WorkHeight + PickupRangeMargin;
    private bool HasJob(JobType type, Point16 position) => (currentJob is Job active && active.Type == type && active.Position.Equals(position)) || jobs.Any(job => job.Type == type && job.Position.Equals(position));
    private bool HasPickup(int index) => (currentJob is Job active && active.Type == JobType.Pickup && active.ItemIndex == index) || jobs.Any(job => job.Type == JobType.Pickup && job.ItemIndex == index);
    private bool HasAcorn() => CountItem(ItemID.Acorn) > 0;

    private protected override GardenNavigator IdleFlight
    {
        get
        {
            if (Main.GameUpdateCount >= mapExpiry) MapForest();
            return flight;
        }
    }

    protected override void OnIdleRestStarted()
    {
        Log($"Patrol reached a rest point; pausing for {idleBehaviorTimer / 60f:0.0}s.");
        DebugChat(Text("Logs.Woodland.Resting", idleBehaviorTimer / 60f));
    }

    protected override void OnIdleWalkChosen()
    {
        Log($"Patrol heading to {idleTargetX / 16f:0.0}; walking for up to {idleBehaviorTimer / 60f:0.0}s.");
        DebugChat(Text("Logs.Woodland.Heading", Language.GetTextValue(patrolDirection < 0 ? "Mods.VeejaRobotAssistant.Dialogue.Left" : "Mods.VeejaRobotAssistant.Dialogue.Right"), idleBehaviorTimer / 60f));
    }

    protected override void OnMovementStuck()
    {
        if (currentJob is Job job)
        {
            currentJob = null;
            Log($"Could not clear an obstacle while approaching {DescribeJob(job)}; discarded the unreachable job and resumed patrol.");
            DebugChat(Text("Logs.Woodland.Obstacle", DescribeJob(job)));
        }
        else
        {
            Log("Could not clear an obstacle while patrolling; reversing patrol direction.");
            DebugChat(Text("Logs.Woodland.PatrolObstacle"));
        }
    }

    protected override NetworkText GetActivityMessage()
    {
        if (!enabled)
            return Message("Dialogue.ActivityPaused");
        if (currentJob is Job job)
            return Message($"Dialogue.WoodlandActivity.{job.Type}", job.Position.X, job.Position.Y);
        return Message(idleResting
            ? "Dialogue.Resting"
            : "Dialogue.Patrolling");
    }

    protected override string GetInventoryStatusText() => Language.GetTextValue("Mods.VeejaRobotAssistant.Dialogue.AcornInventory", CountItem(ItemID.Acorn));

    protected override string DescribeJob(Job? job)
    {
        if (job is not Job value)
            return Text("Logs.Woodland.Job.None");
        string key = value.Type switch
        {
            JobType.ChopTree => "Logs.Woodland.Job.ChopTree",
            JobType.PlantAcorn => "Logs.Woodland.Job.PlantAcorn",
            JobType.Pickup => "Logs.Woodland.Job.Pickup",
            _ => "Logs.Woodland.Job.None"
        };
        return value.Type == JobType.Pickup
            ? Text(key, value.ItemIndex, value.Position.X, value.Position.Y)
            : Text(key, value.Position.X, value.Position.Y);
    }

    protected override bool TryDropPackedRemote(IEntitySource source)
    {
        int index = Item.NewItem(source, NPC.Hitbox, ModContent.ItemType<WoodlandSentinelRemote>(), noBroadcast: true);
        if (index >= 0 && index < Main.maxItems && Main.item[index].ModItem is WoodlandSentinelRemote packed)
        {
            packed.StoreRobot(this);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.SyncItem, number: index);
            return true;
        }
        return false;
    }

    protected override Job ReadJobExtraAI(BinaryReader reader)
    {
        return new Job((JobType)reader.ReadByte(), new Point16(reader.ReadInt16(), reader.ReadInt16()));
    }
}

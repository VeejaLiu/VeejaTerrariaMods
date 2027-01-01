using System;
using System.IO;
using Terraria;
using Terraria.ID;
using VeejaRobotAssistant.Common.Upgrades;

namespace VeejaRobotAssistant.Content.Robots.Shared;

public enum WorkState : byte { Scan, Busy, Idle, Supplies, Space, Blocked, Paused, Repair, Interaction }

// 最近 3600 个模拟帧，暂停与空闲分开。A tick may finish at most one field action.
public sealed class WorkMeter
{
    internal const int MaxLevel = 4;
    internal static int Clamp(int level) => Math.Clamp(level, 1, MaxLevel);
    internal static int Duration(int level) => level switch { 2 => 36, 3 => 24, 4 => 18, _ => 48 };
    internal static int Material(int level) => Math.Min(level, 2);
    internal static int Cost(int level) => level == 3 ? 16 : UpgradeBars.Cost(level);
    public int Level { get; internal set; } = 1;
    public int Harvests { get; private set; }
    public int Plants { get; private set; }
    public int IdleTicks { get; private set; }
    public WorkState State { get; internal set; }
    public bool Logging { get; internal set; }
    private byte[]? history;
    private int index;
    private int elapsed;

    internal bool Advance(WorkState state)
    {
        // 面板暂停工作，保留打开前的状态。Keep the pre-interaction reason visible.
        if (state != WorkState.Interaction) State = state;
        history ??= new byte[3600];
        index = (index + 1) % history.Length;
        switch (history[index])
        {
            case 1: Harvests--; break;
            case 2: Plants--; break;
            case 3: IdleTicks--; break;
        }
        bool idle = state is WorkState.Scan or WorkState.Idle or WorkState.Supplies or WorkState.Space or WorkState.Blocked;
        history[index] = idle ? (byte)3 : (byte)0;
        if (idle) IdleTicks++;
        return ++elapsed % 60 == 0;
    }

    internal void Record(bool planting)
    {
        if (history == null) return;
        if (history[index] == 3) IdleTicks--;
        if (planting) Plants++;
        else Harvests++;
        history[index] = planting ? (byte)2 : (byte)1;
    }

    internal void Write(BinaryWriter writer)
    {
        writer.Write((byte)Level);
        writer.Write((ushort)Harvests);
        writer.Write((ushort)Plants);
        writer.Write((ushort)IdleTicks);
        writer.Write((byte)State);
        writer.Write(Logging);
    }

    internal void Read(BinaryReader reader)
    {
        Level = Clamp(reader.ReadByte());
        Harvests = reader.ReadUInt16();
        Plants = reader.ReadUInt16();
        IdleTicks = reader.ReadUInt16();
        State = (WorkState)reader.ReadByte();
        Logging = reader.ReadBoolean();
    }
}

public abstract partial class StorageRobotBase<TJob> where TJob : struct, ISentinelJob
{
    // Only the two field robots use timed actions. Fishing has its own cast cycle.
    // 花圃和林地共用动作时钟，钓鱼保留独立的抛竿周期。
    protected virtual bool UsesWorkCycle => false;
    public WorkMeter Work { get; } = new();
    protected WorkState waitReason = WorkState.Scan;
    private int logSeconds;

    public void UpgradeWork(Player player, int expected)
    {
        if (!UsesWorkCycle || Work.Level != expected || expected >= WorkMeter.MaxLevel ||
            Main.netMode == NetmodeID.MultiplayerClient || !player.active || player.dead ||
            !NPC.active || NPC.life <= 0 || !player.WithinRange(NPC.Center, 400f) ||
            !UpgradeBars.TrySpend(player, WorkMeter.Material(expected), WorkMeter.Cost(expected))) return;
        Work.Level++;
        UpgradeApplied();
    }

    public void SetWorkLogging(bool active)
    {
        if (!UsesWorkCycle || Main.netMode == NetmodeID.MultiplayerClient || active == Work.Logging) return;
        Work.Logging = active;
        logSeconds = 0;
        Mod.Logger.Info($"[Work {Name} #{NPC.whoAmI}] logging={active}");
        NPC.netUpdate = true;
    }

    private void MeasureWork()
    {
        if (!UsesWorkCycle || Main.netMode == NetmodeID.MultiplayerClient) return;
        WorkState state = Rebuilding || Recovering ? WorkState.Repair : !enabled ? WorkState.Paused :
            interactionWasOpen ? WorkState.Interaction : currentJob.HasValue || jobs.Count > 0 ? WorkState.Busy : waitReason;
        if (!Work.Advance(state)) return;
        if (Main.netMode == NetmodeID.Server && RobotUi.IsOpen(NPC.whoAmI)) NPC.netUpdate = true;
        if (Work.Logging && ++logSeconds >= 10)
        {
            logSeconds = 0;
            Mod.Logger.Info($"[Work {Name} #{NPC.whoAmI}] tick={Main.GameUpdateCount} state={state} wait={waitReason} level={Work.Level} queued={jobs.Count} harvest={Work.Harvests} plant={Work.Plants} idleTicks={Work.IdleTicks}");
        }
    }
}

using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using VeejaRobotAssistant.Common.Configs;
using VeejaRobotAssistant.Common.Upgrades;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant.Content.Robots.Mining;

public sealed partial class MiningStation
{
    internal static MiningAutomationConfig Automation => ModContent.GetInstance<RobotAssistantClientConfig>().Mining;
    internal enum Part { Movement = 1, Cargo = 2 }
    internal const int MaxCargoSlots = RobotCargo.MaxSlots;
    private int movement = 1, cargoLevel = 1;
    internal int CargoSize => RobotCargo.Capacity(cargoLevel);
    private static float MoveSpeed(int level) => RobotMovement.Speed(2f, level);
#if VEEJA_DEV
    private static DeveloperConfig Developer => ModContent.GetInstance<RobotAssistantClientConfig>().Developer;
    internal static bool Accelerated => Main.netMode == NetmodeID.SinglePlayer && Developer.FastMiningTest;
    private static bool FreeMaterials => Main.netMode == NetmodeID.SinglePlayer && Developer.UnlimitedSupplies;
    internal void SetTestLevels(bool max)
    {
        if (Main.netMode != NetmodeID.SinglePlayer || !CheckRoom(true)) return;
        int level = max ? MaxLevel : 1;
        int slots = RobotCargo.Capacity(level);
        if (Fleet.Any(m => m.Cargo.Skip(slots).Any(item => !item.IsAir)))
        {
            Main.NewText(Text("UnloadBeforeReset"));
            return;
        }
        movement = cargoLevel = level;
        foreach (var miner in Fleet)
            miner.Cargo = RobotCargo.Resize(miner.Cargo, slots);
    }

    private static int TravelBudget => Accelerated ? 4096 : 0;
    private static int WorkBudget => Accelerated ? 64 : 1;
#else
    internal const bool Accelerated = false;
    private const int TravelBudget = 0;
    private const int WorkBudget = 1;
#endif
    private string TravelSpeed => Accelerated ? "instant" : $"{RobotMovement.Percent(movement)}%";
    internal int Level(Part part) => part == Part.Movement ? movement : cargoLevel;
    internal const int MaxLevel = UpgradeBars.MaxLevel;
    internal static string UpgradeBenefit(Part part, int level)
    {
        bool max = level >= MaxLevel;
        if (part == Part.Movement) return Text(max ? "MovementMax" : "MovementGain");
        return max ? Text("CargoMax", RobotCargo.Capacity(level))
            : Text("CargoGain", RobotCargo.Capacity(level), RobotCargo.Capacity(level + 1));
    }

    internal static int UpgradeCost(int level) => UpgradeBars.Cost(level, fleet: true);
    internal static string UpgradeLabel(int level) =>
        Text(level == 1 ? "UpgradeIron" : "UpgradeGold", UpgradeCost(level));

    private int StoredBars(int level) => Storage().SelectMany(slots => slots)
        .Where(item => UpgradeBars.Accepts(item, level)).Sum(item => item.stack);

    private int clientIron, clientGold;
    internal int AvailableBars(int level) => UpgradeBars.Available(Main.LocalPlayer, level) +
        (RobotUi.Remote ? (level == 1 ? clientIron : clientGold) : StoredBars(level));

    internal static bool SpendBars(Player player, int level, System.Collections.Generic.IEnumerable<Item> stored) =>
        UpgradeBars.TrySpend(level, player.inventory.Take(50).Concat(stored), slot =>
        {
            if (slot < 50 && Main.netMode == NetmodeID.Server) Network.SyncSlot(player, slot);
        }, fleet: true);

    internal bool Upgrade(Part part, Player player)
    {
        int level = Level(part);
        if (part is not (Part.Movement or Part.Cargo) ||
            Main.netMode == NetmodeID.MultiplayerClient || level >= MaxLevel || !CheckRoom(true)) return false;
        if (!SpendBars(player, level, Storage().SelectMany(slots => slots)))
        {
            Main.NewText(Text("NeedBars", UpgradeLabel(level)));
            return false;
        }
        switch (part)
        {
            case Part.Movement:
                movement++;
                break;
            case Part.Cargo:
                cargoLevel++;
                foreach (var miner in Fleet)
                {
                    miner.Cargo = RobotCargo.Resize(miner.Cargo, CargoSize);
                }
                break;
        }
        StationLog($"upgrade part={part} level={Level(part)} ticksPerHit={DigTicks} movement={TravelSpeed} cargo={CargoSize}");
        Main.NewText(Text("Upgraded", Text(part + "Section"), Level(part)));
        return true;
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AutoFishingByVeeja;

// The next drop can be a new item type. Partial stacks alone are not free space.
internal sealed class CatchHandling
{
    internal const int LootWaitTicks = 20;
    private int wait;
    private bool caught;

    internal static bool HasSpace(Player player)
    {
        for (int i = 0; i < 50; i++)
            if (player.inventory[i].IsAir) return true;
        return player.IsVoidVaultEnabled && System.Array.Exists(player.bank4.item, item => item.IsAir);
    }

    internal void Reset()
    {
        caught = false;
        wait = 0;
    }

    internal void RecordCatch() => caught = true;

    // Never run on startup or on an empty reel. Give vanilla pickup time between crates.
    internal bool Waiting(Player player, bool autoOpen)
    {
        if (wait > 0)
        {
            wait--;
            return true;
        }
        if (caught && autoOpen && Main.mouseItem.IsAir && HasSpace(player))
        {
            for (int i = 0; i < 50; i++)
            {
                Item item = player.inventory[i];
                if (item.IsAir || item.favorited || (uint)item.type >= ItemID.Sets.IsFishingCrate.Length ||
                    !ItemID.Sets.IsFishingCrate[item.type] || !ItemLoader.CanRightClick(item)) continue;
                int type = item.type, stack = item.stack;
                player.OpenFishingCrate(type);
                ItemLoader.RightClick(item, player);
                // A mod may prevent consumption. Do not repeatedly roll the same crate.
                caught = item.IsAir || item.type != type || item.stack < stack;
                wait = LootWaitTicks;
                return true;
            }
        }
        Reset();
        return false;
    }
}

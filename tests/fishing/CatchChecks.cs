// Only compiled by tests/fishing/run.py into a temporary server test package.
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AutoFishingByVeeja;

public sealed class CatchChecks : ModSystem
{
    public override void PostSetupRecipes()
    {
        if (!Main.dedServ || Environment.GetEnvironmentVariable("VEEJA_FISHING_TEST") != "1") return;
        try
        {
            var player = new Player();
            var handling = new CatchHandling();
            static void Check(bool ok, string message)
            {
                if (!ok) throw new Exception(message);
            }
            Main.mouseItem = new Item();
            Check(CatchHandling.HasSpace(player), "empty backpack");
            for (int i = 0; i < 50; i++) player.inventory[i] = new Item(ItemID.Bass, 2);
            Check(!CatchHandling.HasSpace(player), "partial stack is not an empty slot");
            player.voidVaultInfo[0] = true;
            Check(CatchHandling.HasSpace(player), "open void bag");
            foreach (Item item in player.bank4.item) item.SetDefaults(ItemID.Bass);
            Check(!CatchHandling.HasSpace(player), "full vault");
            Item crate = player.inventory[0] = new Item(ItemID.WoodenCrate, 4);
            handling.RecordCatch();
            Check(!handling.Waiting(player, true) && crate.stack == 4, "full inventory");
            player.inventory[1].TurnToAir();
            Check(!handling.Waiting(player, true) && crate.stack == 4, "no catch");
            handling.RecordCatch();
            Check(!handling.Waiting(player, false) && crate.stack == 4, "disabled");
            crate.favorited = true;
            handling.RecordCatch();
            Check(!handling.Waiting(player, true) && crate.stack == 4, "favorite");
            crate.favorited = false;
            handling.RecordCatch();
            Check(handling.Waiting(player, true) && crate.stack == 3, "one crate");
            for (int i = 0; i < CatchHandling.LootWaitTicks; i++)
                Check(handling.Waiting(player, true) && crate.stack == 3, "wait between crates");
            player.inventory[1].SetDefaults(ItemID.Bass);
            Check(!handling.Waiting(player, true) && crate.stack == 3, "recheck space");
            Console.WriteLine("FISHING-CHECK PASS");
        }
        catch (Exception e) { Console.WriteLine("FISHING-CHECK FAIL " + e); }
    }
}

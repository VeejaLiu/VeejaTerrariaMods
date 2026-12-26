using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using VeejaRobotAssistant.Content.Robots.Mining;

namespace VeejaRobotAssistant;

public sealed class RobotUiHooks : ModSystem
{
    public override void Load()
    {
        if (Main.dedServ) return;
        On_ItemSlot.LeftClick_ItemArray_int_int += Left;
        On_ItemSlot.RightClick_ItemArray_int_int += Right;
    }

    public override void Unload()
    {
        if (Main.dedServ) return;
        On_ItemSlot.LeftClick_ItemArray_int_int -= Left;
        On_ItemSlot.RightClick_ItemArray_int_int -= Right;
    }

    public override void OnWorldUnload() => RobotUi.ResetWorld();

    // Draw a preview only. Vanilla inventory, equipment, trash and saved characters
    // must never be able to consume a copy of the server's cursor stack.
    public override void PostDrawInterface(SpriteBatch spriteBatch)
    {
        if (!RobotUi.BlocksInventory || RobotUi.Cursor.IsAir) return;
        Item shown = RobotUi.Cursor;
        ItemSlot.Draw(spriteBatch, ref shown, ItemSlot.Context.MouseItem, Main.MouseScreen + new Vector2(8, 8));
    }

    private static void Left(On_ItemSlot.orig_LeftClick_ItemArray_int_int orig, Item[] inv, int context, int slot)
    {
        if (!Intercept(inv, context, slot, false)) orig(inv, context, slot);
    }

    private static void Right(On_ItemSlot.orig_RightClick_ItemArray_int_int orig, Item[] inv, int context, int slot)
    {
        if (!Intercept(inv, context, slot, true)) orig(inv, context, slot);
    }

    private static bool Intercept(Item[] inv, int context, int slot, bool right)
    {
        if (!RobotUi.BlocksInventory || inv != Main.LocalPlayer.inventory ||
            context != ItemSlot.Context.InventoryItem || (uint)slot >= 50) return false;
        if (right ? Main.mouseRight && Main.mouseRightRelease : Main.mouseLeft && Main.mouseLeftRelease)
        {
            if (ItemSlot.ShiftInUse && !right)
                RobotUi.ShiftDeposit(slot, ModContent.GetInstance<MiningUI>().HandlingUpgrades);
            else
                RobotUi.InventoryClick(slot, right ? UiClick.Right : UiClick.Left);
            if (right) Main.mouseRightRelease = false;
            else Main.mouseLeftRelease = false;
        }
        return true;
    }
}

public sealed class RobotUiPlayer : ModPlayer
{
    public override void PlayerDisconnect()
    {
        if (Main.netMode == NetmodeID.Server)
            RobotUi.End(Player, disconnected: true);
    }

    public override void UpdateDead()
    {
        if (Main.netMode == NetmodeID.Server) RobotUi.End(Player);
        else if (Player.whoAmI == Main.myPlayer) RobotUi.Close();
    }

    public override void PostUpdate()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI == Main.myPlayer)
            RobotUi.TickRefresh();
        if (Main.netMode == NetmodeID.Server) RobotUi.TickServer(Player);
    }
}

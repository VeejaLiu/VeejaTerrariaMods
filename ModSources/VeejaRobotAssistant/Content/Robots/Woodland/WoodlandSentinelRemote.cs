using System.IO;
using Terraria.ModLoader.IO;
using Terraria.ID;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant.Content.Robots.Woodland;

public sealed class WoodlandSentinelRemote : SentinelRemote<WoodlandSentinelRobot>
{
    protected override int ValueInSilver => 60;

    private byte trees = WoodlandTrees.All;
    protected override void RestoreSpecialty(WoodlandSentinelRobot robot) => robot.RestoreTrees(trees);
    protected override void PackSpecialty(WoodlandSentinelRobot robot) => trees = robot.TreeMask;
    protected override void SaveSpecialty(TagCompound tag) => tag[WoodlandTrees.SaveKey] = trees;
    protected override void LoadSpecialty(TagCompound tag) => trees = WoodlandTrees.Load(tag);
    protected override void SendSpecialty(BinaryWriter writer) => writer.Write(trees);
    protected override void ReceiveSpecialty(BinaryReader reader) => trees = reader.ReadByte();

    public override void AddRecipes()
    {
        foreach (int axe in new[] { ItemID.CopperAxe, ItemID.TinAxe })
            CreateRecipe().Specialize().AddIngredient(axe).AddIngredient(ItemID.Acorn, 10).Register();
    }
}

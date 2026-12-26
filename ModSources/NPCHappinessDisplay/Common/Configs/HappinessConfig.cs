using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace NPCHappinessDisplay.Common.Configs;

public sealed class HappinessConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(true)]
    public bool ShowPanel { get; set; } = true;
}

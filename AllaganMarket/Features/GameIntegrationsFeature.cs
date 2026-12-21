using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Wizard;

namespace AllaganMarket.Features;

public class GameIntegrationsFeature(IEnumerable<IFormField<Configuration>> settings) : Feature<Configuration>(
    [
    ],
    settings)
{
    public override string Name { get; } = "游戏功能";

    public override string Description { get; } = "在游戏界面中启用市场功能。";
}

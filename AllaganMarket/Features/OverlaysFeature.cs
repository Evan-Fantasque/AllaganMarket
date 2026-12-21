using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Wizard;

using AllaganMarket.Settings;

namespace AllaganMarket.Features;

public class OverlaysFeature(IEnumerable<IFormField<Configuration>> settings) : Feature<Configuration>(
    [
        typeof(ShowRetainerOverlaySetting)
    ],
    settings)
{
    public override string Name { get; } = "悬浮窗";

    public override string Description { get; } =
        "打开对应的游戏界面时显示悬浮窗。";
}

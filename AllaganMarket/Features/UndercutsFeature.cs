using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Wizard;

using AllaganMarket.Settings;

namespace AllaganMarket.Features;

public class UndercutsFeature(IEnumerable<IFormField<Configuration>> settings) : Feature<Configuration>(
    [
        typeof(UndercutBySetting),
        typeof(UndercutComparisonSetting),
    ],
    settings)
{
    public override string Name { get; } = "压价提醒";

    public override string Description { get; } = "选择如何判断和提醒压价。";
}

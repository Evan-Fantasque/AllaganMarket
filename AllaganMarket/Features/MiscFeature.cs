using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Wizard;

using AllaganMarket.Settings;

namespace AllaganMarket.Features;

public class MiscFeature(IEnumerable<IFormField<Configuration>> settings) : Feature<Configuration>(
    [
        typeof(AddTitleMenuButtonSetting),
        typeof(AddDtrBarEntrySetting)
    ],
    settings)
{
    public override string Name { get; } = "其他功能";

    public override string Description { get; } = "调整其他使用偏好。";
}

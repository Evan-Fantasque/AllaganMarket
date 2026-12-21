using System;
using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class RoundToSetting : IntegerFormField<Configuration>, ISetting
{
    public RoundToSetting(ImGuiService imGuiService) : base(imGuiService)
    {
    }

    public override int DefaultValue { get; set; } = 1;

    public override string Key { get; set; } = "RoundTo";

    public override string Name { get; set; } = "建议价取整单位";

    public override string HelpText { get; set; } =
        "将建议价取整为此数值的倍数。设为 1 时保留个位数。";

    public override string Version { get; set; } = "1.0.0.1";

    public SettingType Type { get; set; } = SettingType.Undercutting;

    public bool ShowInSettings => true;
}

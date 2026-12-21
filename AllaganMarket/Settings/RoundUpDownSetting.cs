using System;
using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;


public class RoundUpDownSetting : BooleanFormField<Configuration>, ISetting
{
    public RoundUpDownSetting(ImGuiService imGuiService)
            : base(imGuiService)
    {
    }
    public override bool DefaultValue { get; set; } = false;

    public override string Key { get; set; } = "RoundUpDown";

    public override string Name { get; set; } = "向上取整";

    public override string HelpText { get; set; } = "勾选后向上取整，否则向下取整。向上取整可能使建议价高于最低价。";

    public override string Version { get; set; } = "1.0.0.1";

    public SettingType Type { get; set; } = SettingType.Undercutting;

    public bool ShowInSettings => true;
}


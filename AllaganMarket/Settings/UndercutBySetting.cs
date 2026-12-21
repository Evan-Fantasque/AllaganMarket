using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class UndercutBySetting : IntegerFormField<Configuration>, ISetting
{
    public UndercutBySetting(ImGuiService imGuiService) : base(imGuiService)
    {
    }

    public override int DefaultValue { get; set; } = 5;

    public override string Key { get; set; } = "UndercutBy";

    public override string Name { get; set; } = "降价金额";

    public override string HelpText { get; set; } =
        "从市场最低价中减去多少金币来计算建议价。";

    public override string Version { get; set; } = "1.0.0.1";

    public SettingType Type { get; set; } = SettingType.Undercutting;

    public bool ShowInSettings => true;
}

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class UndercutAllowFallbackSetting : BooleanFormField<Configuration>, ISetting
{
    public UndercutAllowFallbackSetting(ImGuiService imGuiService) : base(imGuiService)
    {
    }

    public override bool DefaultValue { get; set; } = true;

    public override string Key { get; set; } = "UndercutAllowFallback";

    public override string Name { get; set; } = "无同品质报价时参考其他品质";

    public override string HelpText { get; set; } =
        "没有对应品质的报价时，允许参考另一品质的价格。例如没有高品质报价时使用普通品质报价。";

    public override string Version { get; set; } = "1.1.0.9";

    public SettingType Type { get; set; } = SettingType.Undercutting;

    public bool ShowInSettings => true;
}

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class HighlightingRetainerListSetting(ImGuiService imGuiService)
    : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = true;

    public override string Key { get; set; } = "HighlightRetainerList";

    public override string Name { get; set; } = "高亮雇员列表";

    public override string HelpText { get; set; } =
        "在雇员列表中突出显示被压价或需要更新价格的雇员。";

    public override string Version { get; set; } = "1.0.0.3";

    public SettingType Type { get; set; } = SettingType.Highlighting;

    public bool ShowInSettings => true;
}

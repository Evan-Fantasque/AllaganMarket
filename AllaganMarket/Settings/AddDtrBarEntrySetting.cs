using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class AddDtrBarEntrySetting(ImGuiService imGuiService) : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = false;

    public override string Key { get; set; } = "AddDtrBarEntry";

    public override string Name { get; set; } = "在服务器信息栏显示压价提醒";

    public override string HelpText { get; set; } =
        "在服务器信息栏显示被压价的在售物品数量。";

    public override string Version { get; set; } = "1.0.0";

    public SettingType Type { get; set; } = SettingType.Features;

    public bool ShowInSettings => true;
}

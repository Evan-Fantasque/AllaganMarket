using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class AddTitleMenuButtonSetting(ImGuiService imGuiService)
    : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = false;

    public override string Key { get; set; } = "AddTitleMenuButton";

    public override string Name { get; set; } = "在标题菜单显示快捷入口";

    public override string HelpText { get; set; } =
        "在卫月标题菜单中添加 Allagan Market 按钮。";

    public override string Version { get; set; } = "1.0.0";

    public SettingType Type { get; set; } = SettingType.Features;

    public bool ShowInSettings => true;
}

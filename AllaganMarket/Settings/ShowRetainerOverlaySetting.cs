using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ShowRetainerOverlaySetting(ImGuiService imGuiService)
    : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = true;

    public override string Key { get; set; } = "ShowRetainerOverlay";

    public override string Name { get; set; } = "显示雇员悬浮窗";

    public override string HelpText { get; set; } =
        "使用传唤铃时，在雇员列表、出售列表和定价窗口旁显示市场信息。";

    public override string Version { get; set; } = "1.0.0";

    public SettingType Type { get; set; } = SettingType.Overlays;

    public bool ShowInSettings => true;
}

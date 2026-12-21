using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class RetainerOverlayCollapsedSetting(ImGuiService imGuiService) : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = true;

    public override string Key { get; set; } = "RetainerOverlayCollapsed";

    public override string Name { get; set; } = "折叠雇员悬浮窗";

    public override string HelpText { get; set; } = "折叠雇员悬浮窗中的详细信息。";

    public override string Version { get; set; } = "1.0.0";

    public SettingType Type { get; set; } = SettingType.Overlays;

    public bool ShowInSettings => false;
}

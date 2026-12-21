using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ChatNotifyUndercutLoginSetting(ImGuiService imGuiService)
    : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = true;

    public override string Key { get; set; } = "ChatNotifyUndercutLogin";

    public override string Name { get; set; } = "登录时显示压价通知";

    public override string HelpText { get; set; } =
        "登录时提醒你哪些在售物品已被压价。";

    public override string Version { get; set; } = "1.0.0";

    public SettingType Type { get; set; } = SettingType.Chat;

    public bool ShowInSettings => true;
}

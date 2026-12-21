using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ChatNotifyUndercutSetting(ImGuiService imGuiService)
    : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = true;

    public override string Key { get; set; } = "ChatNotifyUndercut";

    public override string Name { get; set; } = "物品被压价时发送聊天通知";

    public override string HelpText { get; set; } =
        "在售物品被压价时，在聊天栏显示提醒。";

    public override string Version { get; set; } = "1.0.0";

    public SettingType Type { get; set; } = SettingType.Chat;

    public bool ShowInSettings => true;
}

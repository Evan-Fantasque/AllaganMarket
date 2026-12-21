using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ChatNotifySoldItemSetting(ImGuiService imGuiService) : BooleanFormField<Configuration>(imGuiService), ISetting
{
    public override bool DefaultValue { get; set; } = true;

    public override string Key { get; set; } = "ChatNotifySoldItem";

    public override string Name { get; set; } = "物品售出时发送聊天通知";

    public override string HelpText { get; set; } =
        "查看雇员时，插件会根据库存和金币变化判断物品是否已售出，并在聊天栏提醒。";

    public override string Version { get; set; } = "1.0.0.1";

    public SettingType Type { get; set; } = SettingType.Chat;

    public bool ShowInSettings => true;
}

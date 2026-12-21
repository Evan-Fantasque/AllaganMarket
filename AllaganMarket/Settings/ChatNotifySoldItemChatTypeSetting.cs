using System;

using AllaganLib.Interface.Services;

using AllaganMarket.Settings.Abstract;

using Dalamud.Game.Text;

namespace AllaganMarket.Settings;

public class ChatNotifySoldItemChatTypeSetting : XivChatTypeFormField, ISetting
{
    public ChatNotifySoldItemChatTypeSetting(ImGuiService imGuiService) : base(imGuiService)
    {
    }

    public override Enum DefaultValue { get; set; } = XivChatType.Echo;

    public override string Key { get; set; } = "SoldItemChatType";

    public override string Name { get; set; } = "售出通知频道";

    public override string HelpText { get; set; } =
        "选择物品售出通知使用的聊天频道。";

    public override string Version { get; set; } = "1.0.0.1";

    public SettingType Type { get; set; } = SettingType.Chat;

    public bool ShowInSettings => true;
}

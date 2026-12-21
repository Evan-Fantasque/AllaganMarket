using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Wizard;

using AllaganMarket.Settings;

namespace AllaganMarket.Features;

public class ChatNotificationsFeature(IEnumerable<IFormField<Configuration>> settings) : Feature<Configuration>(
    [
        typeof(ChatNotifyUndercutSetting),
        typeof(ChatNotifyUndercutLoginSetting),
        typeof(ChatNotifySoldItemSetting),
        typeof(ChatNotifyUndercutCharacterSetting),
        typeof(ChatNotifyUndercutGroupingSetting),
    ],
    settings)
{
    public override string Name { get; } = "聊天通知";

    public override string Description { get; } = "选择聊天栏显示的通知。";
}

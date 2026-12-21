using System.Collections.Generic;

using Autofac;

namespace AllaganMarket.Settings.Layout;

public class ChatSettingLayout : SettingPage
{
    public ChatSettingLayout(IComponentContext componentContext) : base(componentContext)
    {
    }

    public override SettingType SettingType => SettingType.Chat;

    public override List<ISettingLayoutItem> GenerateLayoutItems()
    {
        return
        [
            new TextLayoutItem("压价提醒"),
            new SeparatorLayoutItem(),
            new SettingLayoutItem(typeof(ChatNotifyUndercutSetting)),
            new SettingLayoutItem(typeof(ChatNotifyUndercutCharacterSetting)),
            new SettingLayoutItem(typeof(ChatNotifyUndercutGroupingSetting)),
            new SettingLayoutItem(typeof(ChatNotifyUndercutChatTypeSetting)),
            new SpacerLayoutItem(),
            new TextLayoutItem("登录时的压价提醒"),
            new SeparatorLayoutItem(),
            new SettingLayoutItem(typeof(ChatNotifyUndercutLoginSetting)),
            new SettingLayoutItem(typeof(ChatNotifyUndercutLoginChatTypeSetting)),
            new SpacerLayoutItem(),
            new TextLayoutItem("物品售出"),
            new SeparatorLayoutItem(),
            new SettingLayoutItem(typeof(ChatNotifySoldItemSetting)),
            new SettingLayoutItem(typeof(ChatNotifySoldItemChatTypeSetting))
        ];
    }
}

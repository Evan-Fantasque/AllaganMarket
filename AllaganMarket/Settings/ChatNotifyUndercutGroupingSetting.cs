using System;
using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ChatNotifyUndercutGroupingSetting : EnumFormField<ChatNotifyUndercutGrouping, Configuration>, ISetting
{
    public ChatNotifyUndercutGroupingSetting(ImGuiService imGuiService)
        : base(imGuiService)
    {
    }

    public override Enum DefaultValue { get; set; } = ChatNotifyUndercutGrouping.GroupByItem;

    public override string Key { get; set; } = "UndercutGrouping";

    public override string Name { get; set; } = "压价通知分组";

    public override string HelpText { get; set; } =
        "选择如何合并多条压价通知。";

    public override string Version { get; set; } = "1.0.0.1";

    public override bool Equal(Enum item1, Enum item2)
    {
        return Equals(item1, item2);
    }

    public override Dictionary<Enum, string> Choices => new()
    {
        { ChatNotifyUndercutGrouping.Individual, "逐条显示"},
        { ChatNotifyUndercutGrouping.Together, "合并为一条"},
        { ChatNotifyUndercutGrouping.GroupByItem, "按物品"},
        { ChatNotifyUndercutGrouping.GroupByRetainer, "按雇员"},
    };

    public SettingType Type { get; set; } = SettingType.Chat;

    public bool ShowInSettings => true;
}

public enum ChatNotifyUndercutGrouping
{
    Individual,
    Together,
    GroupByItem,
    GroupByRetainer,
}

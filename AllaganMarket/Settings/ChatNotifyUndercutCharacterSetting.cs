using System;
using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ChatNotifyUndercutCharacterSetting(ImGuiService imGuiService)
    : EnumFormField<ChatNotifyCharacterEnum, Configuration>(imGuiService), ISetting
{
    public override Enum DefaultValue { get; set; } = ChatNotifyCharacterEnum.AllCharacters;

    public override string Key { get; set; } = "ChatNotifyUndercutLoginCharacter";

    public override string Name { get; set; } = "压价通知范围";

    public override string HelpText { get; set; } =
        "选择只接收当前角色的压价通知，或接收所有雇员的通知。";

    public override string Version { get; set; } = "1.0.0";

    public override bool Equal(Enum item1, Enum item2)
    {
        return Equals(item1, item2);
    }

    public override Dictionary<Enum, string> Choices { get; } = new()
    {
        { ChatNotifyCharacterEnum.OnlyActiveCharacter, "仅当前角色的雇员" },
        { ChatNotifyCharacterEnum.AllCharacters, "所有雇员" },
    };

    public SettingType Type { get; set; } = SettingType.Chat;

    public bool ShowInSettings => true;
}

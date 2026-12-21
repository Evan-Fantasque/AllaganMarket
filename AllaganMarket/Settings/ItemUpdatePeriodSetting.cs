using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ItemUpdatePeriodSetting(ImGuiService imGuiService)
    : IntegerFormField<Configuration>(imGuiService), ISetting
{
    public override string? Affix { get; } = "m";

    public override int DefaultValue { get; set; } = 300;

    public override string Key { get; set; } = "ItemUpdatePeriod";

    public override string Name { get; set; } = "价格有效期";

    public override string HelpText { get; set; } =
        "超过此时限后，插件会以黄色标记物品，提醒你重新核价。";

    public override string Version { get; set; } = "1.0.0";

    public SettingType Type { get; set; } = SettingType.General;

    public bool ShowInSettings => true;
}

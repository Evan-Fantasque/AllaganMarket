using System;
using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class UndercutComparisonSetting : EnumFormField<UndercutComparison, Configuration>, ISetting
{
    public UndercutComparisonSetting(ImGuiService imGuiService)
        : base(imGuiService)
    {
    }

    public override Enum DefaultValue { get; set; } = UndercutComparison.Any;

    public override string Key { get; set; } = "UndercutComparison";

    public override string Name { get; set; } = "比价范围";

    public override string HelpText { get; set; } = "选择用于判断压价的物品品质。可为单件物品单独设置。无高品质版本的物品不受影响。";

    public override string Version { get; set; } = "1.0.0.1";

    public override bool Equal(Enum item1, Enum item2)
    {
        return Equals(item1, item2);
    }

    public override Dictionary<Enum, string> Choices { get; } = new()
    {
        { UndercutComparison.Any, "不限品质" },
        { UndercutComparison.MatchingQuality, "相同品质" },
        { UndercutComparison.NqOnly, "仅普通品质" },
        { UndercutComparison.HqOnly, "仅高品质" },
    };

    public SettingType Type { get; set; } = SettingType.Undercutting;

    public bool ShowInSettings => true;
}

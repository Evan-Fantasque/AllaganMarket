using System;
using System.Collections.Generic;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;

namespace AllaganMarket.Settings;

public class ViewModeSetting(ImGuiService imGuiService) : EnumFormField<ViewMode, Configuration>(imGuiService), ISetting
{
    public override Enum DefaultValue { get; set; } = ViewMode.Grid;

    public override string Key { get; set; } = "ViewMode";

    public override string Name { get; set; } = "在售与历史记录视图";

    public override string HelpText { get; set; } =
        "选择网格或列表布局。";

    public override string Version { get; set; } = "1.0.0";

    public override bool Equal(Enum item1, Enum item2)
    {
        return Equals(item1, item2);
    }

    public override Dictionary<Enum, string> Choices { get; } = new()
    {
        [ViewMode.Grid] = "网格",
        [ViewMode.List] = "列表",
    };

    public SettingType Type { get; set; } = SettingType.General;

    public bool ShowInSettings => true;
}

using System;

using AllaganLib.Interface.FormFields;
using AllaganLib.Interface.Services;
using AllaganLib.Interface.Widgets;

using AllaganMarket.Models;

namespace AllaganMarket.Tables.Fields;

public class SaleSummaryDateRangeFormField(ImGuiService imGuiService)
    : DateRangeFormField<SaleSummary>(new DateRangePickerWidget(), imGuiService)
{
    public override (DateTime, DateTime)? DefaultValue { get; set; } = null;

    public override string Key { get; set; } = "SaleSummaryDateRange";

    public override string Name { get; set; } = "统计日期范围";

    public override string HelpText { get; set; } = "选择要统计的日期范围。";

    public override string Version { get; set; } = "1.0.0";
}

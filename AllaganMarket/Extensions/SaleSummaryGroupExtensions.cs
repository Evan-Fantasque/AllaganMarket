using AllaganMarket.Models;

namespace AllaganMarket.Extensions;

public static class SaleSummaryGroupExtensions
{
    public static string FormattedName(this SaleSummaryGroup saleSummaryGroup)
    {
        return saleSummaryGroup switch
        {
            SaleSummaryGroup.None => "无",
            SaleSummaryGroup.Item => "物品",
            SaleSummaryGroup.World => "服务器",
            SaleSummaryGroup.IsHq => "高品质",
            SaleSummaryGroup.Owner => "所属角色",
            SaleSummaryGroup.Retainer => "雇员",
            _ => saleSummaryGroup.ToString(),
        };
    }
}

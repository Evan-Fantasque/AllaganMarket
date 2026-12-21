using System.Collections.Generic;

using static AllaganMarket.Settings.SettingType;

namespace AllaganMarket.Settings;

public class SettingTypeConfiguration
{
    private List<SettingType>? settingTypes;

    public static string GetFormattedName(SettingType settingType)
    {
        return settingType switch
        {
            Chat => "聊天通知",
            General => "常规",
            Undercutting => "压价设置",
            SettingType.Features => "功能",
            Overlays => "悬浮窗",
            Highlighting => "高亮",
            _ => settingType.ToString(),
        };
    }

    public List<SettingType> GetCategoryOrder()
    {
        return this.settingTypes ??= [General, Undercutting, SettingType.Features, Overlays, Highlighting, Chat];
    }
}

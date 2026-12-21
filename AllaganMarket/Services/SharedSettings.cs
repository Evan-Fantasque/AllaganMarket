using System;
using System.IO;
using System.Linq;

using AllaganMarket.Settings;

using Dalamud.Game.Text;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AllaganMarket.Services;

internal static class SharedSettings
{
    private static readonly Type[] KnownEnums =
    [
        typeof(ViewMode), typeof(UndercutComparison), typeof(ChatNotifyCharacterEnum),
        typeof(ChatNotifyUndercutGrouping), typeof(XivChatType),
    ];

    public static Configuration Load(string file)
    {
        if (!File.Exists(file))
        {
            return new Configuration();
        }

        var data = JObject.Parse(File.ReadAllText(file));
        var settings = data["EnumSettings"] as JObject;
        data.Remove("EnumSettings");

        // Never resolve type names from the file. Read only the plugin's declared model.
        var json = JsonSerializer.Create(new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
        var result = data.ToObject<Configuration>(json) ?? throw new InvalidDataException("配置为空。");
        if (settings != null)
        {
            foreach (var pair in settings.Properties().Where(p => p.Name != "$type"))
            {
                var name = (string?)pair.Value["Type"];
                var type = KnownEnums.SingleOrDefault(t => t.FullName == name);
                if (type == null || !Enum.TryParse(type, (string?)pair.Value["Value"], out var value))
                {
                    throw new InvalidDataException("无法读取原版枚举设置，已停止加载以保护配置。");
                }

                result.EnumSettings[pair.Name] = (Enum)value;
            }
        }

        result.IsDirty = (bool?)data["IsDirty"] ?? false;
        return result;
    }

    public static void Write(Configuration config, string file)
    {
        // Emit the same metadata as the original assembly for switching back.
        var json = JsonSerializer.Create(new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Objects });
        var data = JObject.FromObject(config, json);
        foreach (var field in data.Descendants().OfType<JProperty>().Where(p => p.Name == "$type"))
        {
            field.Value = field.Value.ToString().Replace(", AllaganMarketCN", ", AllaganMarket");
        }

        if (data["EnumSettings"] is JObject settings)
        {
            foreach (var entry in settings.Properties().Select(p => p.Value).OfType<JObject>())
            {
                if ((string?)entry["Assembly"] == "AllaganMarketCN")
                {
                    entry["Assembly"] = "AllaganMarket";
                }
            }
        }

        File.WriteAllText(file, data.ToString(Formatting.Indented));
    }
}

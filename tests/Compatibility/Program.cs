using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json.Nodes;
using AllaganMarket.Services;

var root = Directory.CreateTempSubdirectory("am-cn-test-");
try
{
    var active = false;
    var cn = Path.Combine(root.FullName, "AllaganMarketCN");
    var files = new MarketFiles(cn, () => active);
    var paths = new[] { files.Settings, files.SaleItems, files.SoldItems, files.Prices };
    void Write(string dir)
    {
        foreach (var path in paths)
            File.WriteAllText(Path.Combine(dir, Path.GetFileName(path)), "new");
    }

    File.WriteAllText(files.SoldItems, "before");
    if (files.CanWrite()) throw new Exception("Concurrent change not detected.");
    files = new MarketFiles(cn, () => active);
    active = true;
    try
    {
        files.Commit(Write);
        throw new Exception("Conflict did not block writer.");
    }
    catch (IOException) { }
    active = false;
    files.Commit(Write);
    var backup = Directory.GetFiles(cn, "SoldItems.csv", SearchOption.AllDirectories).Single();
    if (File.ReadAllText(backup) != "before" || paths.Any(p => File.ReadAllText(p) != "new"))
        throw new Exception("Failed to back up or write data.");
    Console.WriteLine("PASS conflict, external modification, backup and shared files");

    var release = Path.GetFullPath(args[0]);
    var dalamud = Environment.GetEnvironmentVariable("DALAMUD_HOME")!;
    AssemblyLoadContext.Default.Resolving += (context, name) =>
    {
        foreach (var dir in new[] { release, dalamud })
        {
            var file = Path.Combine(dir, name.Name + ".dll");
            if (File.Exists(file)) return context.LoadFromAssemblyPath(file);
        }
        return null;
    };

    var asm = Assembly.LoadFrom(Path.Combine(release, "AllaganMarketCN.dll"));
    var plugin = asm.GetType("AllaganMarket.AllaganMarketPlugin", true)!;
    foreach (var iface in plugin.GetInterfaces().Where(i => i.Name is "IAsyncDalamudPlugin" or "IAsyncDisposable"))
        if (plugin.GetInterfaceMap(iface).TargetMethods.Any(m => m.DeclaringType != plugin))
            throw new Exception("Conflict guard is not the async entry point.");
    var settings = asm.GetType("AllaganMarket.Services.SharedSettings", true)!;
    var input = files.Settings;
    if (args.Length > 1)
        File.Copy(args[1], input, true);
    else
        File.WriteAllText(input, """
            {"$type":"AllaganMarket.Configuration, AllaganMarket","EnumSettings":{"ViewMode":{"Type":"AllaganMarket.Settings.ViewMode","Assembly":"AllaganMarket","Value":"Grid"}},"Characters":{},"Gil":{"12":3000},"Version":1}
            """);
    var config = settings.GetMethod("Load")!.Invoke(null, [input])!;
    var output = Path.Combine(root.FullName, "roundtrip.json");
    settings.GetMethod("Write")!.Invoke(null, [config, output]);
    var original = JsonNode.Parse(File.ReadAllText(input))!;
    var result = JsonNode.Parse(File.ReadAllText(output))!;
    foreach (var key in new[] { "$type", "EnumSettings", "Version" })
        if (!JsonNode.DeepEquals(original[key], result[key])) throw new Exception("Mismatch: " + key);
    if (File.ReadAllText(output).Contains(", AllaganMarketCN"))
        throw new Exception("CN metadata leaked into upstream configuration.");
    settings.GetMethod("Load")!.Invoke(null, [output]);
    Console.WriteLine("PASS async entry point and original JSON compatibility");
    if (args.Length > 1)
        foreach (var kv in original.AsObject())
            if (!JsonNode.DeepEquals(kv.Value, result[kv.Key])) throw new Exception("Changed property: " + kv.Key);
}
finally
{
    root.Delete(true);
}

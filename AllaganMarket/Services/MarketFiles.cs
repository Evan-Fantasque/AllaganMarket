using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace AllaganMarket.Services;

// Keep the upstream filenames. A second writer must never be silently overwritten.
internal sealed class MarketFiles
{
    private readonly Dictionary<string, string?> baseline = new();
    private readonly string backup;
    private readonly Func<bool> conflict;
    private bool backedUp;

    internal MarketFiles(string pluginDirectory, Func<bool> conflict)
    {
        var root = new DirectoryInfo(pluginDirectory);
        var parent = root.Parent ?? throw new IOException("找不到卫月配置目录。");
        this.conflict = conflict;
        this.DirectoryPath = Path.Combine(parent.FullName, "AllaganMarket");
        this.Settings = this.DirectoryPath + ".json";
        this.backup = Path.Combine(root.FullName, "backup", $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(this.DirectoryPath);
        foreach (var file in new[] { this.Settings, this.SaleItems, this.SoldItems, this.Prices })
        {
            this.baseline[file] = Fingerprint(file);
        }
    }

    public string DirectoryPath { get; }

    public string Settings { get; }

    public string SaleItems => Path.Combine(this.DirectoryPath, "SaleItems.csv");

    public string SoldItems => Path.Combine(this.DirectoryPath, "SoldItems.csv");

    public string Prices => Path.Combine(this.DirectoryPath, "MarketPriceCache.csv");

    public bool CanWrite() => !this.conflict() && this.baseline.All(p => Fingerprint(p.Key) == p.Value);

    public void Commit(Action<string> writeFiles)
    {
        if (!this.CanWrite())
        {
            throw new IOException("原版已启用或市场文件已被其他程序修改，已取消保存。");
        }

        var staging = Directory.CreateTempSubdirectory("AllaganMarketCN-");
        try
        {
            writeFiles(staging.FullName);
            var paths = this.baseline.Keys.ToArray();
            var changes = paths.Where(file =>
            {
                var source = Path.Combine(staging.FullName, Path.GetFileName(file));
                return (Fingerprint(source) ?? throw new IOException("保存文件不完整。")) != this.baseline[file];
            }).ToArray();
            if (changes.Length == 0)
            {
                return;
            }

            if (!this.backedUp)
            {
                Directory.CreateDirectory(this.backup);
                foreach (var path in paths.Where(File.Exists))
                {
                    File.Copy(path, Path.Combine(this.backup, Path.GetFileName(path)));
                }

                this.backedUp = true;
            }

            foreach (var file in changes)
            {
                var source = Path.Combine(staging.FullName, Path.GetFileName(file));
                var temp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    File.Copy(source, temp);
                    if (!this.CanWrite())
                    {
                        throw new IOException("检测到并发修改，已停止保存。");
                    }

                    var written = Fingerprint(temp);
                    File.Move(temp, file, true);
                    this.baseline[file] = written;
                }
                finally
                {
                    File.Delete(temp);
                }
            }
        }
        finally
        {
            staging.Delete(true);
        }
    }

    private static string? Fingerprint(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
}

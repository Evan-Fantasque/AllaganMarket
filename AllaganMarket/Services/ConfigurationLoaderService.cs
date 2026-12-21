using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using AllaganLib.Data.Service;

using AllaganMarket.Extensions;
using AllaganMarket.Models;

using Dalamud.Plugin;
using Dalamud.Plugin.Services;

using Lumina.Excel;
using Lumina.Excel.Sheets;

using Microsoft.Extensions.Hosting;

namespace AllaganMarket.Services;

public class ConfigurationLoaderService(
    CsvLoaderService csvLoaderService,
    IDalamudPluginInterface pluginInterface,
    IPluginLog pluginLog,
    ExcelSheet<Item> itemSheet) : IHostedService
{
    private readonly MarketFiles files = new(
        pluginInterface.GetPluginConfigDirectory(),
        () => pluginInterface.InstalledPlugins.Any(p =>
            p.IsLoaded && string.Equals(p.InternalName, "AllaganMarket", StringComparison.OrdinalIgnoreCase)));
    private Configuration? configuration;
    private bool blocked;

    /// <inheritdoc/>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Configuration GetConfiguration()
    {
        if (this.configuration == null)
        {
            var loaded = SharedSettings.Load(this.files.Settings);
            this.LoadCsvs(loaded);
            this.configuration = loaded;
        }

        return this.configuration;
    }

    public void Save()
    {
        if (this.blocked || this.configuration == null)
        {
            return;
        }

        try
        {
            this.configuration.IsDirty = false;
            this.files.Commit(path =>
            {
                SharedSettings.Write(this.configuration, Path.Combine(path, "AllaganMarket.json"));
                this.SaveCsvs(path);
            });
        }
        catch (Exception ex)
        {
            this.blocked = true;
            pluginLog.Error(ex, "已暂停写入共享文件。请确认原版已关闭并重新加载国服版。");
        }
    }

    /// <inheritdoc/>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        this.Save();
        pluginLog.Verbose("Stopping configuration loader, saving.");
        return Task.CompletedTask;
    }

    private void LoadCsvs(Configuration configuration)
    {
        try
        {
            var saleItems = csvLoaderService.LoadCsv<SaleItem>(
                this.files.SaleItems,
                out var failedLines);
            configuration.SaleItems = saleItems.GroupBy(c => c.RetainerId).ToDictionary(c => c.Key, c => c.ToArray().FillList(c.Key));
            if (failedLines.Any())
            {
                throw new InvalidDataException("SaleItems.csv 包含无法解析的数据，已停止加载。");
            }
        }
        catch (FileNotFoundException)
        {
        }

        try
        {
            var sold = csvLoaderService
                                      .LoadCsv<SoldItem>(
                                          this.files.SoldItems,
                                          out var failedSales).ToList();
            if (failedSales.Any())
            {
                throw new InvalidDataException("SoldItems.csv 包含无法解析的数据，已停止加载。");
            }

            configuration.Sales = sold.GroupBy(c => c.RetainerId).ToDictionary(c => c.Key, c => c.ToList());
        }
        catch (FileNotFoundException)
        {
        }

        try
        {
            var marketPriceCaches = csvLoaderService
                .LoadCsv<MarketPriceCache>(
                    this.files.Prices,
                    out var failedPrices);
            if (failedPrices.Any())
            {
                throw new InvalidDataException("MarketPriceCache.csv 包含无法解析的数据，已停止加载。");
            }

            marketPriceCaches = marketPriceCaches.Where(c => !c.IsHq || (c.IsHq && (itemSheet.GetRowOrDefault(c.ItemId)?.CanBeHq ?? false))).ToList();

            configuration.MarketPriceCache = marketPriceCaches.Where(c => c.LastUpdated != DateTime.UnixEpoch).GroupBy(c => c.WorldId).ToDictionary(c => c.Key, c => c.ToDictionary(d => (d.ItemId, d.IsHq), e => e));
        }
        catch (FileNotFoundException)
        {
        }
    }

    private void SaveCsvs(string path)
    {
        var loadedConfiguration = this.GetConfiguration();
        var items = loadedConfiguration.SaleItems.SelectMany(c => c.Value).ToList();
        var sales = loadedConfiguration.Sales.SelectMany(c => c.Value).ToList();
        var prices = loadedConfiguration.MarketPriceCache.SelectMany(c => c.Value.Values).ToList();
        if (!csvLoaderService.ToCsv(items, Path.Combine(path, "SaleItems.csv")) ||
            !csvLoaderService.ToCsv(sales, Path.Combine(path, "SoldItems.csv")) ||
            !csvLoaderService.ToCsv(prices, Path.Combine(path, "MarketPriceCache.csv")))
        {
            throw new IOException("市场记录写入暂存目录失败，已保留原文件。");
        }
    }
}

# Allagan Market 国服适配版

**1.4.0.4 · API 15 · 简体中文测试版**。基于 [Critical-Impact/AllaganMarket](https://github.com/Critical-Impact/AllaganMarket/tree/ae150f9366e3c42173362c566f7817c8de56fbd7) 的 1.4.0.2，适配国服卫月 15.0.4.3。游戏内同步仍需实测。

## 卫月安装

1. 退出雇员对话，先停用原版 Allagan Market 及旧的开发版。保留配置和数据。
2. 在卫月设置的「实验性」页面，向自定义插件仓库添加以下地址，点击加号并保存。

```text
https://raw.githubusercontent.com/Evan-Fantasque/AllaganMarket/plugin-repo/pluginmaster.json
```

3. 在插件安装器刷新列表，搜索 **Allagan Market 国服版**，认准内部名 `AllaganMarketCN`。安装后用 `/amarket` 打开主窗口，`/amconfig` 打开设置。
4. 切回原版时先停用国服版。不要在卸载原版时清除共享数据。

## 共享数据与切换

国服版使用独立的安装标识，与原版共用 `pluginConfigs/AllaganMarket.json` 和 `pluginConfigs/AllaganMarket/` 下的 `SaleItems.csv`、`SoldItems.csv`、`MarketPriceCache.csv`，无需复制或改名。每次运行第一次写入有变化的文件前，现有文件都会备份到 `pluginConfigs/AllaganMarketCN/backup/` 下的独立目录。回退数据时先停用两版，将备份的 JSON 放回 `pluginConfigs`，CSV 放回 `pluginConfigs/AllaganMarket`。

若原版已运行，国服版拒绝启动。若原版后启动，国服版检测到后停止自身服务，卫月开关可能仍显示开启。两版不能同时使用。若外部文件发生变化，国服版暂停保存，防止覆盖数据。切换前务必先关闭当前版本，避免丢失未保存的更改。

## 发布方式

推送到 `cn/api15` 后，GitHub Actions 会测试、编译并校验包内容。只有版本号递增才会更新 [插件源](https://github.com/Evan-Fantasque/AllaganMarket/tree/plugin-repo) 的清单、下载包、校验和与源码链接。旧版本的包保持原样。

## 游戏内验证

- 召唤有在售物品的雇员，打开出售列表，对比名称、数量、单价和顺序。切换到空雇员后再切回，确认没有串号或凭空新增的成交记录。
- 保持出售列表打开，重新加载**本分支**，检查能否自行恢复。核对主窗口、悬浮窗、压价设置和销售记录中的中文显示。
- 若持续等待，在卫月日志中查找 `[CN] 雇员出售列表同步超时`。它会指出未就绪的环节。其他插件的库存警告需单独处理。

## 修复范围和构建

本分支移除了 Allagan Market 对 `containerInfoNetworkHook` 的依赖，使用卫月框架更新事件和 FFXIVClientStructs 的库存接口。初始同步前校验雇员身份、20 个出售栏位、价格和列表或摘要。连续两次读取的余额和物品一致后才用于销售核对。窗口尚未就绪时自动重试，切换雇员时丢弃未完成的读取。未修改其他插件。外部库界面、调试信息和部分游戏枚举仍可能显示英文。

在 Windows 上使用 .NET 10 SDK，设置 `DALAMUD_HOME` 指向包含 API 15 程序集的目录。GitHub Actions 固定使用上游 15.0.4.3 依赖。离线检查只覆盖数据校验与连续读取，无法模拟游戏内存和窗口时序。

```powershell
dotnet run --project tests/MarketSnapshot -c Release
dotnet build AllaganMarket -c Release
```

## Upstream README

![Logo](AllaganMarket/Images/logo_small.png)

## Overview

**Allagan Market** is a Dalamud plugin designed to help you track your retainer sales across all your characters. It provides detailed information on your active and historical sales, as well as tracks undercutting in real-time.

## Features

- **Retainer Sale Tracking**: Automatically tracks all retainer listings across all characters.
- **Historical Sales Data**: Provides a record of all previous sales, allowing you to track and analyze your sales history.
- **Undercutting Detection**: Identifies when your items are undercut, helping you stay competitive on the market board.
- **Multi-Character Support**: Consolidates data from all your characters to give you a complete market overview.
- **Universalis Integration**: Uses Universalis to provide market price updates in real-time.
- **Customizable Filters**: Filter sales data by various criteria such as item, date range, world, and more.
- **Notifications**: Get notified when your items are sold or undercut.
- **CSV Export**: Export your sales data for external analysis.
- **Visual Overlays**: Includes overlay windows for easy tracking of retainer sales and undercutting.

## Getting Started

1. Install Allagan Market through the Dalamud plugin installer.
2. A configuration wizard will come up when the plugin is initially installed.
3. Once configured, visit each of your retainers to perform an initial scan.

## Commands

- `/allaganmarket` or `/amarket` - Opens the main plugin window.

## Dependencies

This plugin relies on several core libraries and services:
- **Universalis API**: For real-time market price updates.
- **AllaganLib**: A helper library 

## Contributing

Contributions are welcome! Feel free to open issues or submit pull requests on the GitHub repository.

## Check out my other plugins

- [Allagan Tools](https://github.com/Critical-Impact/InventoryTools)
- [Allagan Item Search](https://github.com/Critical-Impact/AllaganItemSearch)
- [Allagan Market](https://github.com/Critical-Impact/AllaganMarket)
- [Allagan Tetris](https://github.com/Critical-Impact/AllaganTetris)
- [Tippy](https://github.com/Critical-Impact/Tippy)
- [Automount BGM](https://github.com/Critical-Impact/AutoMountBgm)
- [Fantasy Player](https://github.com/Critical-Impact/FantasyPlayer)


# Allagan Market 国服适配版

**1.4.0.3 · API 15 · 简体中文测试版**。基于 [Critical-Impact/AllaganMarket](https://github.com/Critical-Impact/AllaganMarket/tree/ae150f9366e3c42173362c566f7817c8de56fbd7) 的 1.4.0.2，由 Evan-Fantasque 的社区分支维护。目标客户端为国服 `2026.11.25.0000.0000`，本地构建使用国服 Dalamud 15.0.4.3。尚需在游戏中验证，勿同时加载两个版本。

## 试用与回退

1. 先退出雇员对话并停用原版。备份卫月配置目录下的 `pluginConfigs/AllaganMarket` 文件夹和同名 JSON（如有）。国服版沿用原版内部名称和存储格式，试用时可能写入同一份历史记录。
2. 在 [Actions 构建记录](https://github.com/Evan-Fantasque/AllaganMarket/actions/workflows/build.yml?query=branch%3Acn%2Fapi15) 选择本分支最近通过的运行，下载 `AllaganMarket-CN-api15`。解压构建产物，再把其中的 `latest.zip` 完整解压到独立文件夹。若拿到的是插件包，直接解压到能看到 `AllaganMarket.dll` 和依赖文件即可。
3. 在卫月设置的开发插件位置添加解压后的 `AllaganMarket.dll`，在开发插件列表中启用。输入 `/amarket` 打开主界面，输入 `/amconfig` 打开设置。
4. 回退时停用国服版，移除开发插件路径，再启用原版。需要恢复记录时先保留试用期间的新数据，在两版均停用时恢复备份。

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


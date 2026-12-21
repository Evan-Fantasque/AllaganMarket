using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AllaganLib.Shared.Windows;

using AllaganMarket.Mediator;
using AllaganMarket.Windows;

using DalaMock.Host.Mediator;

using Dalamud.Game.Command;
using Dalamud.Plugin.Services;

using Microsoft.Extensions.Hosting;

namespace AllaganMarket.Services;

public class CommandService : IHostedService
{
    private readonly ICommandManager commandManager;
    private readonly MediatorService mediatorService;

    private readonly List<CommandRegistration> commands;
    private readonly Dictionary<string, CommandInfo> owned = new();

    public CommandService(ICommandManager commandManager, MediatorService mediatorService)
    {
        this.commandManager = commandManager;
        this.mediatorService = mediatorService;
        this.commands = new List<CommandRegistration>
        {
            new("/allaganmarket",
                "打开 Allagan Market 主窗口。",
                (args) => this.mediatorService.Publish(new ToggleWindowMessage(typeof(MainWindow)))),

            new("/amarket",
                "等同于 /allaganmarket。",
                (args) => this.mediatorService.Publish(new ToggleWindowMessage(typeof(MainWindow)))),

            new("/amconfig",
                "打开 Allagan Market 设置。",
                (args) => this.mediatorService.Publish(new ToggleWindowMessage(typeof(ConfigWindow)))),

            new("/amdebug",
                "打开 Allagan Market 调试窗口。",
                (args) => this.mediatorService.Publish(new ToggleWindowMessage(typeof(AllaganDebugWindow)))),
        };
    }


    public Task StartAsync(CancellationToken cancellationToken)
    {
        foreach (var cmd in this.commands)
        {
            var handler = new CommandInfo((_, args) => cmd.Action(args))
            {
                HelpMessage = cmd.HelpMessage,
            };
            if (this.commandManager.AddHandler(cmd.Name, handler))
            {
                this.owned.Add(cmd.Name, handler);
            }
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        foreach (var (name, handler) in this.owned)
        {
            if (this.commandManager.Commands.TryGetValue(name, out var current) && ReferenceEquals(current, handler))
            {
                this.commandManager.RemoveHandler(name);
            }
        }

        this.owned.Clear();

        return Task.CompletedTask;
    }

    private record CommandRegistration(string Name, string HelpMessage, Action<string> Action);
}

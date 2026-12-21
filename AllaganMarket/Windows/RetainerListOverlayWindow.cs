using System;
using System.Linq;
using System.Numerics;

using AllaganMarket.Mediator;
using AllaganMarket.Services;
using AllaganMarket.Services.Interfaces;
using AllaganMarket.Settings;

using DalaMock.Host.Mediator;
using DalaMock.Shared.Interfaces;

using Dalamud.Interface;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin.Services;

using Humanizer;

using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace AllaganMarket.Windows;

public class RetainerListOverlayWindow : OverlayWindow
{
    private readonly ICharacterMonitorService characterMonitorService;
    private readonly SaleTrackerService saleTrackerService;
    private readonly IClientState clientState;
    private readonly Configuration configuration;
    private readonly ItemUpdatePeriodSetting updatePeriodSetting;
    private readonly IFont font;
    private readonly RetainerOverlayCollapsedSetting overlayCollapsedSetting;
    private readonly ShowRetainerOverlaySetting retainerOverlaySetting;
    private readonly UndercutService undercutService;
    private readonly HighlightingRetainerListSetting retainerListSetting;
    private bool showAllRetainers;

    public RetainerListOverlayWindow(
        IAddonLifecycle addonLifecycle,
        IGameGui gameGui,
        IPluginLog logger,
        MediatorService mediator,
        ImGuiService imGuiService,
        ICharacterMonitorService characterMonitorService,
        SaleTrackerService saleTrackerService,
        IClientState clientState,
        Configuration configuration,
        ItemUpdatePeriodSetting updatePeriodSetting,
        IFont font,
        RetainerOverlayCollapsedSetting overlayCollapsedSetting,
        ShowRetainerOverlaySetting retainerOverlaySetting,
        UndercutService undercutService,
        HighlightingRetainerListSetting retainerListSetting)
        : base(addonLifecycle, gameGui, logger, mediator, imGuiService, "雇员列表悬浮窗")
    {
        this.characterMonitorService = characterMonitorService;
        this.saleTrackerService = saleTrackerService;
        this.clientState = clientState;
        this.configuration = configuration;
        this.updatePeriodSetting = updatePeriodSetting;
        this.font = font;
        this.overlayCollapsedSetting = overlayCollapsedSetting;
        this.retainerOverlaySetting = retainerOverlaySetting;
        this.undercutService = undercutService;
        this.retainerListSetting = retainerListSetting;
        this.AttachAddon("RetainerList", AttachPosition.Right);
        this.Flags = ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoResize |
                     ImGuiWindowFlags.NoSavedSettings;
        this.Size = null;
        this.RespectCloseHotkey = false;
    }

    public bool IsCollapsed
    {
        get => this.overlayCollapsedSetting.CurrentValue(this.configuration);

        set => this.overlayCollapsedSetting.UpdateFilterConfiguration(this.configuration, value);
    }

    public override bool DrawConditions()
    {
        return this.retainerOverlaySetting.CurrentValue(this.configuration) && base.DrawConditions();
    }

    public override void PreOpenCheck()
    {
        base.PreOpenCheck();
        if (this.IsOpen && !this.clientState.IsLoggedIn)
        {
            this.IsOpen = false;
        }
    }

    public override void Draw()
    {
        var collapsed = this.IsCollapsed;

        var currentCursorPosX = ImGui.GetCursorPosX();

        this.SizeConstraints = new WindowSizeConstraints()
        {
            MaximumSize = new Vector2(360, 800) * ImGui.GetIO().FontGlobalScale,
        };

        if (collapsed && ImGuiService.DrawIconButton(this.font, FontAwesomeIcon.ChevronRight, ref currentCursorPosX))
        {
            this.IsCollapsed = false;
        }

        if (!collapsed && ImGuiService.DrawIconButton(this.font, FontAwesomeIcon.ChevronLeft, ref currentCursorPosX))
        {
            this.IsCollapsed = true;
        }

        if (collapsed)
        {
            return;
        }

        ImGui.SameLine();
        ImGui.Text("Allagan Market");

        ImGui.SameLine();

        currentCursorPosX = ImGui.GetWindowSize().X;

        if (ImGuiService.DrawIconButton(
                this.font,
                FontAwesomeIcon.Bars,
                ref currentCursorPosX,
                "打开 Allagan Market 主窗口。",
                true))
        {
            this.MediatorService.Publish(new ToggleWindowMessage(typeof(MainWindow)));
        }

        ImGui.SameLine();

        if (ImGuiService.DrawIconButton(
                this.font,
                FontAwesomeIcon.Cog,
                ref currentCursorPosX,
                "打开 Allagan Market 设置。",
                true))
        {
            this.MediatorService.Publish(new ToggleWindowMessage(typeof(ConfigWindow)));
        }

        ImGui.SameLine();

        if (ImGuiService.DrawIconButton(
                this.font,
                FontAwesomeIcon.Eye,
                ref currentCursorPosX,
                "切换需要更新的雇员的显示方式。",
                true,
                this.showAllRetainers ? null : ImGuiColors.ParsedGrey))
        {
            this.showAllRetainers = !this.showAllRetainers;
        }

        ImGui.SameLine();

        var retainerHighlighting = this.retainerListSetting.CurrentValue(this.configuration);
        if (ImGuiService.DrawIconButton(
                this.font,
                FontAwesomeIcon.Lightbulb,
                ref currentCursorPosX,
                "切换雇员列表高亮。",
                true,
                retainerHighlighting ? null : ImGuiColors.ParsedGrey))
        {
            this.retainerListSetting.UpdateFilterConfiguration(this.configuration, !retainerHighlighting);
        }

        ImGui.Separator();

        var activeCharacter = this.characterMonitorService.ActiveCharacter;
        if (this.clientState.IsLoggedIn && activeCharacter != null)
        {
            var retainers = this.characterMonitorService.GetRetainers(activeCharacter.CharacterId)
                                .OrderBy(c => c.DisplayOrder).ToList();
            var interval = this.updatePeriodSetting.CurrentValue(this.configuration);
            var retainersToCheck = false;

            using (ImRaii.Table("RetainerList", 4, ImGuiTableFlags.SizingFixedFit))
            {
                ImGui.TableSetupColumn("名称", ImGuiTableColumnFlags.WidthFixed, 100 * ImGui.GetIO().FontGlobalScale);
                ImGui.TableSetupColumn("在售", ImGuiTableColumnFlags.WidthFixed, 50 * ImGui.GetIO().FontGlobalScale);
                ImGui.TableSetupColumn("压价", ImGuiTableColumnFlags.WidthFixed, 70 * ImGui.GetIO().FontGlobalScale);
                ImGui.TableSetupColumn("上次更新", ImGuiTableColumnFlags.WidthFixed, 130 * ImGui.GetIO().FontGlobalScale);
                ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
                ImGui.TableNextColumn();
                ImGui.Text("名称");
                ImGui.TableNextColumn();
                ImGui.Text("在售");
                ImGui.TableNextColumn();
                ImGui.Text("被压价");
                ImGui.TableNextColumn();
                ImGui.Text("需核价");
                foreach (var retainer in retainers)
                {
                    var isUnderCut = false;
                    var needsUpdate = false;
                    DateTime? nextUpdate = null;
                    var sellingCount = 0;
                    if (this.saleTrackerService.SaleItems.TryGetValue(retainer.CharacterId, out var value))
                    {
                        isUnderCut = value.Any(c => this.undercutService.IsItemUndercut(c) ?? false);
                        needsUpdate = value.Any(c => !c.IsEmpty() && this.undercutService.NeedsUpdate(c, interval));
                        nextUpdate = value.Where(c => !c.IsEmpty()).DefaultIfEmpty()
                                         .Min(c => c == null ? null : (DateTime?)this.undercutService.NextUpdateDate(c, interval));
                        sellingCount = value.Count(c => !c.IsEmpty());
                    }

                    if (!isUnderCut && !needsUpdate && !this.showAllRetainers)
                    {
                        continue;
                    }

                    retainersToCheck = true;
                    ImGui.TableNextRow();
                    using var green = ImRaii.PushColor(
                        ImGuiCol.Text,
                        ImGuiColors.HealerGreen,
                        !isUnderCut && !needsUpdate);
                    using var yellow = ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.DalamudYellow, needsUpdate);
                    using var red = ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.DalamudRed, isUnderCut);
                    ImGui.TableNextColumn();
                    ImGui.Text(retainer.Name);
                    green.Pop();
                    yellow.Pop();
                    red.Pop();

                    ImGui.TableNextColumn();
                    ImGui.Text(sellingCount.ToString());

                    ImGui.TableNextColumn();
                    ImGui.Text(isUnderCut ? "是" : "否");

                    ImGui.TableNextColumn();
                    var needsUpdateText = needsUpdate ? "是" : "否";
                    if (nextUpdate != null)
                    {
                        var timeSpan = nextUpdate - DateTime.Now;
                        needsUpdateText += " (" + timeSpan.Value.Humanize(culture: System.Globalization.CultureInfo.GetCultureInfo("zh-CN")) + ")";
                    }

                    ImGui.Text(needsUpdateText);
                }
            }

            if (!retainersToCheck)
            {
                ImGui.Text("所有雇员均已更新。");
            }
        }
        else
        {
            ImGui.Text("请先登录游戏。");
        }
    }
}

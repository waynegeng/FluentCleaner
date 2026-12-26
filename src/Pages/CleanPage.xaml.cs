using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FluentCleaner.Services;

namespace FluentCleaner.Pages;

public sealed partial class CleanPage : Page
{
    private readonly DispatcherQueue _dispatcher;
    private CancellationTokenSource? _monitorCts;
    private DispatcherQueueTimer? _phaseTimer;
    private int _phaseIndex;
    private static readonly string[] _phasesZh = ["扫描中...", "清理中...", "收尾中..."];
    private static readonly string[] _phasesEn = ["Scanning...", "Cleaning...", "Finalizing..."];

    public CleanPage()
    {
        InitializeComponent();
        _dispatcher = DispatcherQueue.GetForCurrentThread();
        ApplyLocalizedTexts();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplyResponsiveLayout();
        RefreshDiskInfo();
        _monitorCts = new CancellationTokenSource();
        _ = MonitorMemoryAsync(_monitorCts.Token);
        SizeChanged += CleanPage_SizeChanged;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _monitorCts?.Cancel();
        SizeChanged -= CleanPage_SizeChanged;
    }

    private void CleanPage_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        ApplyResponsiveLayout();
        _ = e;
    }

    private void ApplyResponsiveLayout()
    {
        bool compact = RootStack.ActualWidth < 620;
        if (compact)
        {
            Grid.SetRow(MemoryCard, 0);
            Grid.SetColumn(MemoryCard, 0);
            Grid.SetColumnSpan(MemoryCard, 2);

            Grid.SetRow(DiskCard, 1);
            Grid.SetColumn(DiskCard, 0);
            Grid.SetColumnSpan(DiskCard, 2);

            Grid.SetRow(BoostButton, 0);
            Grid.SetColumn(BoostButton, 0);
            Grid.SetColumnSpan(BoostButton, 2);

            Grid.SetRow(DeepCleanButton, 1);
            Grid.SetColumn(DeepCleanButton, 0);
            Grid.SetColumnSpan(DeepCleanButton, 2);
        }
        else
        {
            Grid.SetRow(MemoryCard, 0);
            Grid.SetColumn(MemoryCard, 0);
            Grid.SetColumnSpan(MemoryCard, 1);

            Grid.SetRow(DiskCard, 0);
            Grid.SetColumn(DiskCard, 1);
            Grid.SetColumnSpan(DiskCard, 1);

            Grid.SetRow(BoostButton, 0);
            Grid.SetColumn(BoostButton, 0);
            Grid.SetColumnSpan(BoostButton, 1);

            Grid.SetRow(DeepCleanButton, 0);
            Grid.SetColumn(DeepCleanButton, 1);
            Grid.SetColumnSpan(DeepCleanButton, 1);
        }
    }

    private async Task MonitorMemoryAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            int mem = CleanService.GetMemoryUsagePercent();
            _dispatcher.TryEnqueue(() =>
            {
                MemoryBar.Value = mem;
                MemoryText.Text = $"{mem}%";
            });
            try { await Task.Delay(2000, ct); } catch (TaskCanceledException) { break; }
        }
    }

    private void RefreshDiskInfo()
    {
        var (totalGB, freeGB, usedPercent) = CleanService.GetCDriveInfo();
        DiskBar.Value = usedPercent;
        DiskText.Text = LocalizationService.IsEnglish
            ? $"{freeGB} GB free / {totalGB} GB"
            : $"{freeGB} GB 可用 / {totalGB} GB";
    }

    private async void BoostButton_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true, LocalizationService.T("正在加速...", "Boosting..."));
        long freedMB = await CleanService.BoostAsync();
        SetBusy(false);
        RefreshDiskInfo();
        ShowResult(freedMB);
    }

    private async void DeepCleanButton_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true, LocalizationService.T("正在深度清理...", "Deep cleaning..."));
        var settings = ConfigManager.Load();
        long freedMB = await CleanService.DeepCleanAsync(settings.IncludePath);
        SetBusy(false);
        RefreshDiskInfo();
        ShowResult(freedMB);

        var dialog = new ContentDialog
        {
            XamlRoot = this.XamlRoot,
            Title = LocalizationService.T("确认清理还原点", "Confirm restore points cleanup"),
            Content = LocalizationService.T("清理系统还原点可能导致无法恢复系统，确定要继续吗？", "Deleting restore points may prevent system rollback. Continue?"),
            PrimaryButtonText = LocalizationService.T("确定", "Confirm"),
            CloseButtonText = LocalizationService.T("跳过", "Skip")
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            CleanService.DeleteRestorePoints();
    }

    private void SetBusy(bool busy, string? message = null)
    {
        BoostButton.IsEnabled = !busy;
        DeepCleanButton.IsEnabled = !busy;
        BusyCard.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        CleanProgressRing.IsActive = busy;

        if (busy)
            StartPhaseAnimation();
        else
            StopPhaseAnimation();

        if (busy && message is not null)
        {
            StatusBar.Severity = InfoBarSeverity.Informational;
            StatusBar.Title = message;
            StatusBar.Message = "";
            StatusBar.IsOpen = true;
        }
    }

    private void ShowResult(long freedMB)
    {
        string msg = freedMB >= 1024
            ? LocalizationService.T($"清理完成，释放了 {freedMB / 1024.0:F2} GB 空间", $"Done, released {freedMB / 1024.0:F2} GB")
            : LocalizationService.T($"清理完成，释放了 {freedMB} MB 空间", $"Done, released {freedMB} MB");

        StatusBar.Severity = InfoBarSeverity.Success;
        StatusBar.Title = LocalizationService.T("完成", "Completed");
        StatusBar.Message = msg;
        StatusBar.IsOpen = true;
    }

    private void StartPhaseAnimation()
    {
        var phases = GetPhases();
        _phaseIndex = 0;
        BusyPhaseText.Text = phases[_phaseIndex];
        _phaseTimer ??= DispatcherQueue.CreateTimer();
        _phaseTimer.Interval = TimeSpan.FromMilliseconds(900);
        _phaseTimer.Tick -= PhaseTimer_Tick;
        _phaseTimer.Tick += PhaseTimer_Tick;
        _phaseTimer.Start();
    }

    private void StopPhaseAnimation()
    {
        _phaseTimer?.Stop();
        BusyPhaseText.Text = LocalizationService.T("已完成", "Done");
    }

    private void PhaseTimer_Tick(DispatcherQueueTimer sender, object args)
    {
        var phases = GetPhases();
        _phaseIndex = (_phaseIndex + 1) % phases.Length;
        BusyPhaseText.Text = phases[_phaseIndex];
    }

    private string[] GetPhases() => LocalizationService.IsEnglish ? _phasesEn : _phasesZh;

    private void ApplyLocalizedTexts()
    {
        PageTitleText.Text = LocalizationService.T("优化加速", "Home");
        PageDescText.Text = LocalizationService.T("清理临时文件，可选用 Mem Reduct。", "Clean temporary files, optionally using Mem Reduct.");
        MemoryTitleText.Text = LocalizationService.T("内存占用", "Memory Usage");
        DiskTitleText.Text = LocalizationService.T("C 盘空间", "C Drive Space");
        BoostButton.Content = LocalizationService.T("立即加速", "Quick Boost");
        DeepCleanButton.Content = LocalizationService.T("深度清理", "Deep Clean");
        NotesTitleText.Text = LocalizationService.T("功能说明", "Feature Notes");
        Note1Text.Text = LocalizationService.T("立即加速：清理常见缓存。如已配置 Mem Reduct，同时整理内存。", "Quick Boost clears caches and runs Mem Reduct if supplied.");
        Note2Text.Text = LocalizationService.T("深度清理：清理范围更广（含系统下载缓存与临时后缀文件），建议先保存工作。", "Deep Clean: broader cleanup scope, save your work first.");
        BusyHintText.Text = LocalizationService.T("清理过程中请勿关闭程序。", "Please keep the app open during cleanup.");
    }
}


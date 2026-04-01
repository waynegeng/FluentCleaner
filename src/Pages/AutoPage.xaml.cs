using System;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FluentCleaner.Services;

namespace FluentCleaner.Pages;

public sealed partial class AutoPage : Page
{
    private AppSettings _settings;

    public AutoPage()
    {
        InitializeComponent();
        _settings = ConfigManager.Load();
        ApplyLocalizedTexts();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _settings = ConfigManager.Load();
        EnableSwitch.IsOn = _settings.AutoCleanEnabled == "True";
        ModeCombo.SelectedIndex = _settings.AutoCleanMode;
        IntervalBox.Value = _settings.AutoCleanTime;
        ThresholdBox.Value = _settings.AutoCleanRoom;

        PathsBox.Text = string.Join(Environment.NewLine, _settings.IncludePath);

        UpdateVisibility();
    }

    private void EnableSwitch_Toggled(object sender, RoutedEventArgs e)
    {
        if (_settings == null) return;
        _settings.AutoCleanEnabled = EnableSwitch.IsOn ? "True" : "False";
        ConfigManager.Save(_settings);
        UpdateVisibility();
    }

    private void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_settings == null) return;
        _settings.AutoCleanMode = ModeCombo.SelectedIndex;
        ConfigManager.Save(_settings);
        UpdateVisibility();
    }

    private void IntervalBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
    {
        if (_settings == null || double.IsNaN(args.NewValue)) return;
        _settings.AutoCleanTime = (int)args.NewValue;
        ConfigManager.Save(_settings);
    }

    private void ThresholdBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
    {
        if (_settings == null || double.IsNaN(args.NewValue)) return;
        _settings.AutoCleanRoom = (int)args.NewValue;
        ConfigManager.Save(_settings);
    }

    private void PathsBox_LostFocus(object sender, RoutedEventArgs e)
    {
        _settings.IncludePath = PathsBox.Text
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .Where(p => p.Length > 0)
            .ToArray();
        ConfigManager.Save(_settings);
    }

    private void UpdateVisibility()
    {
        var show = EnableSwitch.IsOn ? Visibility.Visible : Visibility.Collapsed;
        ModeCard.Visibility = show;
        PathsCard.Visibility = show;

        if (EnableSwitch.IsOn)
        {
            IntervalPanel.Visibility = ModeCombo.SelectedIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
            ThresholdPanel.Visibility = ModeCombo.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void ApplyLocalizedTexts()
    {
        PageTitleText.Text = LocalizationService.T("自动清理", "Auto Clean");
        PageDescText.Text = LocalizationService.T("配置自动清理策略。", "Configure auto-clean strategy.");
        EnableTitleText.Text = LocalizationService.T("启用自动清理", "Enable auto clean");
        EnableDescText.Text = LocalizationService.T("启用后程序将按照策略自动执行清理", "Run cleanup automatically using selected strategy.");
        ModeTitleText.Text = LocalizationService.T("清理模式", "Clean mode");
        ModePeriodicItem.Content = LocalizationService.T("定期清理", "Periodic");
        ModeThresholdItem.Content = LocalizationService.T("剩余空间不足时清理", "When disk space is low");
        IntervalTitleText.Text = LocalizationService.T("清理间隔（天）", "Interval (days)");
        ThresholdTitleText.Text = LocalizationService.T("剩余空间阈值（GB）", "Free space threshold (GB)");
        PathsTitleText.Text = LocalizationService.T("自定义清理路径", "Custom paths");
        PathsDescText.Text = LocalizationService.T("每行一个路径，清理时将删除路径下的所有文件", "One path per line. Files under those paths will be removed.");
    }
}


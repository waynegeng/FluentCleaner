using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FluentCleaner.Services;

namespace FluentCleaner.Pages;

public sealed partial class SettingsPage : Page
{
    private AppSettings _settings;
    private bool _loading = true;

    public SettingsPage()
    {
        InitializeComponent();
        _settings = ConfigManager.Load();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _loading = true;
        _settings = ConfigManager.Load();

        ThemeCombo.SelectedIndex = _settings.Theme;
        LanguageCombo.SelectedIndex = _settings.Language;
        ApplyLocalizedTexts();
        _loading = false;
    }

    private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading) return;
        _settings.Theme = ThemeCombo.SelectedIndex;
        ConfigManager.Save(_settings);
        if (Application.Current is App app && app.MainWindowInstance is MainWindow mainWindow)
        {
            mainWindow.ApplyTheme(_settings.Theme);
            mainWindow.RefreshCurrentPage();
        }
        try
        {
            if (_settings.Theme == 0) Application.Current.RequestedTheme = ApplicationTheme.Light;
            else if (_settings.Theme == 1) Application.Current.RequestedTheme = ApplicationTheme.Dark;
        }
        catch (Exception ex)
        {
            _ = ex;
        }
    }

    private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading) return;
        _settings.Language = LanguageCombo.SelectedIndex;
        ConfigManager.Save(_settings);
        LocalizationService.ApplyFromSettings(_settings);
        ApplyLocalizedTexts();
        if (Application.Current is App app && app.MainWindowInstance is MainWindow mainWindow)
        {
            mainWindow.ApplyLocalizedTexts();
            mainWindow.RefreshCurrentPage();
        }
    }

    private void ApplyLocalizedTexts()
    {
        PageTitleText.Text = LocalizationService.T("设置", "Settings");
        ThemeTitleText.Text = LocalizationService.T("主题", "Theme");
        ThemeDescText.Text = LocalizationService.T("选择应用的外观主题。", "Choose app appearance theme.");
        ThemeLightItem.Content = LocalizationService.T("亮色", "Light");
        ThemeDarkItem.Content = LocalizationService.T("暗色", "Dark");
        ThemeSystemItem.Content = LocalizationService.T("跟随系统", "Use system");
        LangTitleText.Text = LocalizationService.T("语言", "Language");
        LangDescText.Text = LocalizationService.T("切换中文/English显示", "Switch interface language.");
        AboutTitleText.Text = LocalizationService.T("关于", "About");
        AboutDescText.Text = LocalizationService.T("FluentCleaner (WinUI 3) - 轻量系统清理工具。", "FluentCleaner (WinUI 3) lightweight system cleaner.");
        GithubLink.Content = LocalizationService.T("GitHub 仓库", "GitHub Repository");
    }
}


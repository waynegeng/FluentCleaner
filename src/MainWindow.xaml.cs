using System;
using System.Collections.Generic;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FluentCleaner.Pages;
using FluentCleaner.Services;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace FluentCleaner;

public sealed partial class MainWindow : Window
{
    private UISettings? _uiSettings;
    private readonly Dictionary<string, Type> _pages = new()
    {
        ["CleanPage"] = typeof(CleanPage),
        ["SeniorPage"] = typeof(SeniorPage),
        ["MorePage"] = typeof(MorePage),
        ["ManualPage"] = typeof(ManualPage),
        ["SettingsPage"] = typeof(SettingsPage),
    };

    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/AppIcon.ico");
        AppWindow.Resize(new Windows.Graphics.SizeInt32(900, 640));
        ApplyLocalizedTexts();
        ApplyTheme(ConfigManager.Load().Theme);
        SizeChanged += MainWindow_SizeChanged;
        NavView.SelectedItem = NavView.MenuItems[0];
    }

    private void MainWindow_SizeChanged(object sender, WindowSizeChangedEventArgs args)
    {
        _ = args;
    }

    public void ApplyTheme(int themeIndex)
    {
        if (Content is not FrameworkElement rootElement) return;
        DetachSystemThemeListener();
        if (themeIndex == 0)
        {
            rootElement.RequestedTheme = ElementTheme.Light;
        }
        else if (themeIndex == 1)
        {
            rootElement.RequestedTheme = ElementTheme.Dark;
        }
        else
        {
            ApplyDetectedSystemTheme(rootElement);
            AttachSystemThemeListener();
        }
    }

    private void ApplyDetectedSystemTheme(FrameworkElement rootElement)
    {
        var settings = _uiSettings ??= new UISettings();
        Color bg = settings.GetColorValue(UIColorType.Background);
        bool isDark = (bg.R + bg.G + bg.B) < 382;
        rootElement.RequestedTheme = isDark ? ElementTheme.Dark : ElementTheme.Light;
    }

    private void AttachSystemThemeListener()
    {
        _uiSettings ??= new UISettings();
        _uiSettings.ColorValuesChanged -= UiSettings_ColorValuesChanged;
        _uiSettings.ColorValuesChanged += UiSettings_ColorValuesChanged;
    }

    private void DetachSystemThemeListener()
    {
        if (_uiSettings is null) return;
        _uiSettings.ColorValuesChanged -= UiSettings_ColorValuesChanged;
    }

    private void UiSettings_ColorValuesChanged(UISettings sender, object args)
    {
        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Normal, () =>
        {
            if (Content is FrameworkElement rootElement)
                ApplyDetectedSystemTheme(rootElement);
        });
    }

    public void ApplyLocalizedTexts()
    {
        HomeNavItem.Content = LocalizationService.T("主页", "Home");
        AdvancedNavItem.Content = LocalizationService.T("高级", "Advanced");
        MoreNavItem.Content = LocalizationService.T("更多", "More");
        ManualNavItem.Content = LocalizationService.T("手册", "Manual");
        SettingsNavItem.Content = LocalizationService.T("设置", "Settings");
        AppTitleText.Text = "FluentCleaner";
    }

    public void RefreshCurrentPage()
    {
        if (ContentFrame.Content is not Page currentPage) return;
        var pageType = currentPage.GetType();
        ContentFrame.Navigate(pageType);
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item && item.Tag is string tag && _pages.TryGetValue(tag, out var pageType))
            ContentFrame.Navigate(pageType);
    }
}


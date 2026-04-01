using Microsoft.UI.Xaml;
using FluentCleaner.Services;

namespace FluentCleaner;

public partial class App : Application
{
    private Window? _window;
    public Window? MainWindowInstance => _window;

    public App()
    {
        var settings = ConfigManager.Load();
        LocalizationService.ApplyFromSettings(settings);
        if (settings.Theme == 0) RequestedTheme = ApplicationTheme.Light;
        else if (settings.Theme == 1) RequestedTheme = ApplicationTheme.Dark;
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }
}


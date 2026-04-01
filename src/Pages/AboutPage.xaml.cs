using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FluentCleaner.Services;

namespace FluentCleaner.Pages;

public sealed partial class AboutPage : Page
{
    private static readonly HttpClient _http = new();

    public AboutPage()
    {
        InitializeComponent();
        ApplyLocalizedTexts();
    }

    private async void CheckUpdateButton_Click(object sender, RoutedEventArgs e)
    {
        CheckUpdateButton.IsEnabled = false;
        StatusBar.Severity = InfoBarSeverity.Informational;
        StatusBar.Title = LocalizationService.T("检查中，请稍后...", "Checking...");
        StatusBar.Message = "";
        StatusBar.IsOpen = true;

        try
        {
            var json = await _http.GetStringAsync("https://wc.dyblog.online/version.json");
            using var doc = JsonDocument.Parse(json);
            var remoteVersion = doc.RootElement.GetProperty("version").GetInt32();
            var localVersion = ConfigManager.Load().Version;

            if (remoteVersion > localVersion)
            {
                StatusBar.Severity = InfoBarSeverity.Success;
                StatusBar.Title = LocalizationService.T("发现新版本", "New version found");
                StatusBar.Message = LocalizationService.T("正在打开发布页面...", "Opening release page...");
                Process.Start(new ProcessStartInfo("https://github.com/darkmatter2048/FluentCleaner/releases")
                {
                    UseShellExecute = true
                });
            }
            else
            {
                StatusBar.Severity = InfoBarSeverity.Success;
                StatusBar.Title = LocalizationService.T("已是最新版本", "Already up to date");
                StatusBar.Message = "";
            }
        }
        catch (Exception ex)
        {
            StatusBar.Severity = InfoBarSeverity.Error;
            StatusBar.Title = LocalizationService.T("检查失败", "Check failed");
            StatusBar.Message = ex.Message;
        }
        finally
        {
            StatusBar.IsOpen = true;
            CheckUpdateButton.IsEnabled = true;
        }
    }

    private void ApplyLocalizedTexts()
    {
        PageTitleText.Text = LocalizationService.T("关于", "About");
        VersionText.Text = LocalizationService.T("版本 5.1.0", "Version 5.1.0");
        GithubLink.Content = LocalizationService.T("GitHub 仓库", "GitHub Repository");
        CheckUpdateButton.Content = LocalizationService.T("检查更新", "Check for updates");
    }
}


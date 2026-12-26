using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FluentCleaner.Services;

namespace FluentCleaner.Pages;

public sealed partial class MorePage : Page
{
    public MorePage()
    {
        InitializeComponent();
        ApplyLocalizedTexts();
    }

    private void DiskCleanup_Click(object sender, RoutedEventArgs e) => CleanService.OpenDiskCleanup();

    private void SpaceSniffer_Click(object sender, RoutedEventArgs e) => CleanService.RunSpaceSniffer();

    private void ApplyLocalizedTexts()
    {
        PageTitleText.Text = LocalizationService.T("更多", "More");
        PageDescText.Text = LocalizationService.T("磁盘工具与项目信息入口。", "Disk tools and project information.");
        DiskCleanupTitleText.Text = LocalizationService.T("磁盘清理", "Disk Cleanup");
        DiskCleanupDescText.Text = LocalizationService.T("打开 Windows 内置 cleanmgr 工具进行系统清理。", "Open built-in cleanmgr for cleanup.");
        DiskCleanupButton.Content = LocalizationService.T("打开磁盘清理", "Open Disk Cleanup");
        DiskAnalyzeTitleText.Text = LocalizationService.T("磁盘分析", "Disk Analyze");
        DiskAnalyzeDescText.Text = LocalizationService.T("打开自备的 SpaceSniffer，未安装时打开 Windows 存储设置。", "Open your copy of SpaceSniffer or fall back to Windows Storage settings.");
        DiskAnalyzeButton.Content = LocalizationService.T("打开磁盘分析", "Open Disk Analyzer");
        AboutTitleText.Text = LocalizationService.T("关于", "About");
        AboutDescText.Text = LocalizationService.T("FluentCleaner (WinUI 3 重构版)。", "FluentCleaner (WinUI 3 rebuilt version).");
        GithubLink.Content = LocalizationService.T("GitHub 仓库", "GitHub Repository");
    }
}


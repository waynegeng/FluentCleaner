using Microsoft.UI.Xaml.Controls;
using FluentCleaner.Services;

namespace FluentCleaner.Pages;

public sealed partial class ManualPage : Page
{
    public ManualPage()
    {
        InitializeComponent();
        ApplyLocalizedTexts();
    }

    private void ApplyLocalizedTexts()
    {
        PageTitleText.Text = LocalizationService.T("使用手册", "Manual");
        PageDescText.Text = LocalizationService.T(
            "下面是主要功能的用途、执行内容与风险提示。",
            "Usage, implementation details, and risk notes of major features.");

        Section1TitleText.Text = LocalizationService.T("立即加速", "Quick Boost");
        Section1BodyText.Text = LocalizationService.T(
            "清理 Prefetch、Temp、Logs 与浏览器缓存，如已配置则调用 Mem Reduct。",
            "Clean Prefetch, Temp, Logs and browser cache, then run Mem Reduct if supplied.");
        Section1RiskText.Text = LocalizationService.T(
            "风险：可能删除临时缓存文件。",
            "Risk: temporary cache files may be removed.");

        Section2TitleText.Text = LocalizationService.T("深度清理", "Deep Clean");
        Section2BodyText.Text = LocalizationService.T(
            "追加清理 SoftwareDistribution、Windows Temp、C盘临时后缀文件与自定义目录。",
            "Also clean SoftwareDistribution, Windows Temp, temp suffix files and custom paths.");
        Section2RiskText.Text = LocalizationService.T(
            "风险：删除范围更广，建议先关闭占用文件程序。",
            "Risk: broader deletion scope, close running apps first.");

        Section3TitleText.Text = LocalizationService.T("高级功能", "Advanced");
        Section3BodyText.Text = LocalizationService.T(
            "包含关闭休眠、迁移虚拟内存、数据迁移（复制→删除→建立符号链接）。",
            "Includes hibernate off, virtual memory migration, and data migration.");
        Section3RiskText.Text = LocalizationService.T(
            "风险：系统设置类操作可能需要重启生效；数据迁移中断可能产生半完成状态。",
            "Risk: system settings may need restart; migration interruption may leave partial state.");

        Section4TitleText.Text = LocalizationService.T("更多工具", "More Tools");
        Section4BodyText.Text = LocalizationService.T(
            "磁盘清理调用 cleanmgr，磁盘分析优先使用自备的 SpaceSniffer，否则打开 Windows 存储设置。",
            "Disk Cleanup calls cleanmgr, Disk Analyze opens SpaceSniffer if supplied or Windows Storage settings otherwise.");
    }
}


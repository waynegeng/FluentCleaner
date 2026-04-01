using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;
using FluentCleaner.Services;

namespace FluentCleaner.Pages;

public sealed partial class SeniorPage : Page
{
    public SeniorPage()
    {
        InitializeComponent();
        ApplyLocalizedTexts();
    }

    private async void ExecuteButton_Click(object sender, RoutedEventArgs e)
    {
        ExecuteButton.IsEnabled = false;
        StatusBar.IsOpen = false;
        try
        {
            bool disableHibernate = HibernateSwitch.IsOn;
            await SystemService.SetHibernateAsync(!disableHibernate);

            if (VMemSwitch.IsOn)
            {
                await SystemService.MigratePageFileAsync();
            }
            else
            {
                await SystemService.ResetPageFileAsync();
            }

            StatusBar.Severity = InfoBarSeverity.Success;
            StatusBar.Title = LocalizationService.T("执行成功", "Completed");
            StatusBar.Message = LocalizationService.T("操作已完成，部分更改可能需要重启生效。", "Done. Some changes may require restart.");
        }
        catch (Exception ex)
        {
            StatusBar.Severity = InfoBarSeverity.Error;
            StatusBar.Title = LocalizationService.T("执行失败", "Failed");
            StatusBar.Message = ex.Message;
        }
        finally
        {
            StatusBar.IsOpen = true;
            ExecuteButton.IsEnabled = true;
        }
    }

    private async void BrowseSource_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FolderPicker();
        picker.SuggestedStartLocation = PickerLocationId.ComputerFolder;
        picker.FileTypeFilter.Add("*");
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle((Application.Current as App)!.GetType()
            .GetField("_window", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(Application.Current) as Window);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
        var folder = await picker.PickSingleFolderAsync();
        if (folder is not null) SourceBox.Text = folder.Path;
    }

    private async void BrowseDest_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FolderPicker();
        picker.SuggestedStartLocation = PickerLocationId.ComputerFolder;
        picker.FileTypeFilter.Add("*");
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle((Application.Current as App)!.GetType()
            .GetField("_window", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(Application.Current) as Window);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
        var folder = await picker.PickSingleFolderAsync();
        if (folder is not null) DestBox.Text = folder.Path;
    }

    private async void MigrateButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SourceBox.Text) || string.IsNullOrWhiteSpace(DestBox.Text))
        {
            StatusBar.Severity = InfoBarSeverity.Warning;
            StatusBar.Title = LocalizationService.T("请先选择文件夹", "Please choose folders first");
            StatusBar.Message = "";
            StatusBar.IsOpen = true;
            return;
        }
        if (SourceBox.Text == DestBox.Text)
        {
            StatusBar.Severity = InfoBarSeverity.Warning;
            StatusBar.Title = LocalizationService.T("源文件夹和目标文件夹不能相同", "Source and destination cannot be the same");
            StatusBar.Message = "";
            StatusBar.IsOpen = true;
            return;
        }

        MigrateButton.IsEnabled = false;
        MigrateProgress.IsIndeterminate = true;
        MigrateProgress.Visibility = Visibility.Visible;
        try
        {
            await SystemService.MoveDirectoryAsync(SourceBox.Text, DestBox.Text, msg =>
            {
                DispatcherQueue.TryEnqueue(() => ProgressText.Text = msg);
            });

            StatusBar.Severity = InfoBarSeverity.Success;
            StatusBar.Title = LocalizationService.T("迁移完成", "Migration completed");
            StatusBar.Message = LocalizationService.T("已成功创建符号链接。", "Symbolic link created successfully.");
        }
        catch (Exception ex)
        {
            StatusBar.Severity = InfoBarSeverity.Error;
            StatusBar.Title = LocalizationService.T("迁移失败", "Migration failed");
            StatusBar.Message = ex.Message;
        }
        finally
        {
            MigrateButton.IsEnabled = true;
            MigrateProgress.IsIndeterminate = false;
            MigrateProgress.Visibility = Visibility.Collapsed;
            ProgressText.Text = "";
            StatusBar.IsOpen = true;
        }
    }

    private void ApplyLocalizedTexts()
    {
        PageTitleText.Text = LocalizationService.T("高级", "Advanced");
        PageDescText.Text = LocalizationService.T("系统级功能，请在了解影响后再执行。", "System-level actions. Review impact before running.");
        HibernateTitleText.Text = LocalizationService.T("关闭休眠", "Disable Hibernate");
        HibernateDescText.Text = LocalizationService.T("关闭后可释放与物理内存等量的磁盘空间（hiberfil.sys）。", "Disabling hibernate can free space used by hiberfil.sys.");
        VMemTitleText.Text = LocalizationService.T("迁移虚拟内存", "Migrate Virtual Memory");
        VMemDescText.Text = LocalizationService.T("将分页文件从 C 盘迁移到最大的非 C 盘 NTFS 分区", "Move pagefile from C drive to the largest non-C NTFS partition.");
        ExecuteButton.Content = LocalizationService.T("执行", "Execute");
        MigrationTitleText.Text = LocalizationService.T("数据迁移", "Data Migration");
        MigrationDescText.Text = LocalizationService.T("把源目录迁移到目标位置后，自动在原路径创建符号链接。", "Move source folder and create a symbolic link at original path.");
        SourceTitleText.Text = LocalizationService.T("源文件夹", "Source folder");
        DestTitleText.Text = LocalizationService.T("目标位置", "Destination");
        SourceBox.PlaceholderText = LocalizationService.T("选择要迁移的文件夹", "Choose source folder");
        DestBox.PlaceholderText = LocalizationService.T("选择目标文件夹", "Choose destination folder");
        BrowseSourceButton.Content = LocalizationService.T("浏览", "Browse");
        BrowseDestButton.Content = LocalizationService.T("浏览", "Browse");
        MigrateButton.Content = LocalizationService.T("开始迁移", "Start migration");
    }
}


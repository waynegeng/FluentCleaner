using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace FluentCleaner.Services;

public static class SystemService
{
    private const string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "FluentCleaner";

    public static bool IsAutoRunEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, false);
        return key?.GetValue(AppName) is not null;
    }

    public static void SetAutoRun(bool enable)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
        if (key is null) return;

        if (enable)
        {
            var exePath = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName ?? "";
            key.SetValue(AppName, exePath);
        }
        else
        {
            key.DeleteValue(AppName, false);
        }
    }

    public static async Task SetHibernateAsync(bool enable)
    {
        var arg = enable ? "-h on" : "-h off";
        await RunPowerShellAsync($"powercfg {arg}");
    }

    public static async Task MigratePageFileAsync()
    {
        await RunPowerShellAsync("Get-WmiObject Win32_PageFileSetting | ForEach-Object { $_.Delete() }");

        var getDisk = @"
            $disks = Get-Volume | Where-Object {
                $_.DriveType -eq 'Fixed' -and
                $_.DriveLetter -ne 'C' -and
                $_.FileSystemType -eq 'NTFS'
            } | Sort-Object -Property Size -Descending | Select-Object -First 1
            $disks.DriveLetter + ':'";

        var disk = (await RunPowerShellAsync(getDisk, captureOutput: true)).Trim();
        if (string.IsNullOrEmpty(disk)) return;

        var setVmem = $@"
            $computer = Get-WmiObject -Class Win32_ComputerSystem
            $phyMem = [math]::Round($computer.TotalPhysicalMemory / 1GB).ToString()
            $initial = [math]::Round($phyMem * 1.5).ToString()
            $pageFile = '{disk}\pagefile.sys'
            Set-WMIInstance -Class Win32_PageFileSetting -Arguments @{{
                Name = $pageFile;
                InitialSize = $initial;
                MaximumSize = $initial
            }}";
        await RunPowerShellAsync(setVmem);
    }

    public static async Task ResetPageFileAsync()
    {
        await RunPowerShellAsync("Get-WmiObject Win32_PageFileSetting | ForEach-Object { $_.Delete() }");
        var setAuto = @"
            $computer = Get-WmiObject -Class Win32_ComputerSystem
            $computer.AutomaticManagedPagefile = $true
            $computer.Put()";
        await RunPowerShellAsync(setAuto);
    }

    public static async Task MoveDirectoryAsync(string source, string destination, Action<string>? progress = null)
    {
        var targetDir = Path.Combine(destination, Path.GetFileName(source));
        progress?.Invoke($"正在复制 {source} ...");
        await Task.Run(() => CopyDirectory(source, targetDir));

        progress?.Invoke("正在删除原始目录...");
        await Task.Run(() => Directory.Delete(source, true));

        progress?.Invoke("正在创建符号链接...");
        await RunCommandAsync("cmd.exe", $"/c mklink /d \"{source}\" \"{targetDir}\"");
    }

    private static void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);
        foreach (var file in Directory.GetFiles(sourceDir))
        {
            File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
        }
        foreach (var dir in Directory.GetDirectories(sourceDir))
        {
            CopyDirectory(dir, Path.Combine(destDir, Path.GetFileName(dir)));
        }
    }

    private static async Task<string> RunPowerShellAsync(string command, bool captureOutput = false)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -Command \"{command.Replace("\"", "\\\"")}\"",
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = captureOutput,
            RedirectStandardError = captureOutput,
        };
        using var proc = Process.Start(psi);
        string output = captureOutput && proc is not null ? await proc.StandardOutput.ReadToEndAsync() : "";
        if (proc is not null) await proc.WaitForExitAsync();
        return output;
    }

    private static async Task RunCommandAsync(string fileName, string arguments)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            CreateNoWindow = true,
            UseShellExecute = false,
        };
        using var proc = Process.Start(psi);
        if (proc is not null) await proc.WaitForExitAsync();
    }
}


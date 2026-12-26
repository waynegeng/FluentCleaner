using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace FluentCleaner.Services;

public static class CleanService
{
    public static async Task<long> BoostAsync()
    {
        long before = GetCDriveUsedMB();
        await Task.Run(() =>
        {
            CleanFolder(@"C:\Windows\Prefetch");
            CleanFolder(Environment.GetEnvironmentVariable("TEMP") ?? Path.GetTempPath());
            CleanFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Logs"));
            CleanBrowserCaches();
        });
        using var memoryTool = RunMemReduct();
        if (memoryTool != null)
        {
            await Task.Delay(3000);
            try { if (!memoryTool.HasExited) memoryTool.Kill(); }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
        }
        long after = GetCDriveUsedMB();
        return Math.Max(before - after, 0);
    }

    public static async Task<long> DeepCleanAsync(string[]? extraPaths = null)
    {
        long before = GetCDriveUsedMB();
        await Task.Run(() =>
        {
            CleanFolder(@"C:\Windows\SoftwareDistribution\Download");
            CleanFolder(@"C:\Windows\Prefetch");
            CleanFolder(@"C:\Windows\Temp");
            CleanFolder(Environment.GetEnvironmentVariable("TEMP") ?? Path.GetTempPath());
            CleanFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Logs"));
            CleanBrowserCaches();
            CleanTmpFilesOnC();
            if (extraPaths is not null)
            {
                foreach (var p in extraPaths)
                    CleanFolder(p);
            }
        });
        long after = GetCDriveUsedMB();
        return Math.Max(before - after, 0);
    }

    public static void DeleteRestorePoints()
    {
        RunCommand("vssadmin", "Delete Shadows /all /quiet");
    }

    public static void OpenDiskCleanup()
    {
        Process.Start(new ProcessStartInfo("cleanmgr") { UseShellExecute = true });
    }

    public static void OpenStorageSense()
    {
        Process.Start(new ProcessStartInfo("ms-settings:storagesense") { UseShellExecute = true });
    }

    public static void RunSpaceSniffer()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Tools", "SpaceSniffer.exe");
        if (File.Exists(path))
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        else
            OpenStorageSense();
    }

    public static (long TotalGB, long FreeGB, double UsedPercent) GetCDriveInfo()
    {
        var drive = new DriveInfo("C");
        long totalGB = drive.TotalSize / (1024L * 1024 * 1024);
        long freeGB = drive.AvailableFreeSpace / (1024L * 1024 * 1024);
        double usedPercent = 100.0 * (drive.TotalSize - drive.AvailableFreeSpace) / drive.TotalSize;
        return (totalGB, freeGB, usedPercent);
    }

    public static int GetMemoryUsagePercent()
    {
        var status = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
        GlobalMemoryStatusEx(ref status);
        return (int)status.dwMemoryLoad;
    }

    private static long GetCDriveUsedMB()
    {
        var drive = new DriveInfo("C");
        return (drive.TotalSize - drive.AvailableFreeSpace) / (1024 * 1024);
    }

    private static void CleanFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath)) return;
        try
        {
            foreach (var file in Directory.EnumerateFiles(folderPath))
            {
                try { File.Delete(file); } catch { }
            }
            foreach (var dir in Directory.EnumerateDirectories(folderPath))
            {
                try { Directory.Delete(dir, true); } catch { }
            }
        }
        catch { }
    }

    private static void CleanBrowserCaches()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        CleanFolder(Path.Combine(local, @"Google\Chrome\User Data\Default\Cache"));
        CleanFolder(Path.Combine(local, @"Microsoft\Edge\User Data\Default\Cache"));
    }

    private static void CleanTmpFilesOnC()
    {
        try
        {
            foreach (var file in Directory.EnumerateFiles(@"C:\", "*.*", new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true
            }))
            {
                if (file.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) ||
                    file.EndsWith(".cache", StringComparison.OrdinalIgnoreCase) ||
                    file.EndsWith(".msp", StringComparison.OrdinalIgnoreCase))
                {
                    try { File.Delete(file); } catch { }
                }
            }
        }
        catch { }
    }

    private static Process? RunMemReduct()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Tools", "memreduct.exe");
        if (!File.Exists(path)) return null;
        return Process.Start(new ProcessStartInfo
        {
            FileName = path,
            Arguments = "/clean /silent",
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Hidden
        });
    }

    private static void RunCommand(string fileName, string arguments)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            CreateNoWindow = true,
            UseShellExecute = false,
        };
        using var proc = Process.Start(psi);
        proc?.WaitForExit(10000);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
}


# FluentCleaner

> [!WARNING]
> 本项目已停止维护。使用清理或迁移功能前，请先备份重要数据。

FluentCleaner 是一个基于 WinUI 3（Windows App SDK）的 Windows 清理与优化工具，使用 .NET 8 开发，界面遵循 Fluent Design 风格。

## 许可与可选工具

项目沿用 [GPLv3](LICENSE)，贡献记录与上游信息见 [NOTICE](NOTICE)。本次修订不再分发 SpaceSniffer 和 Mem Reduct，历史版本未改动。请从干净的输出目录构建，避免旧文件混入安装包。

waynegeng 对自己享有著作权的原创部分另行授予 [MIT 许可](licenses/waynegeng-MIT.txt)，可按该许可单独复用。例如 WinUI 界面和安装脚本中的原创代码。由上游移植的代码、原有配置、图标及第三方工具保留各自的许可。项目整体仍适用 GPL-3.0。

默认可以清理缓存、查看系统信息和打开 Windows 存储设置。如需使用第三方工具，请按各自条款获取可信副本，自行放在程序目录的 `Tools` 子目录下，文件名分别为 `SpaceSniffer.exe` 和 `memreduct.exe`。请勿将个人添加的工具打入发布包。

## 功能概览

- 一键加速：清理常见缓存，可配合自备的 Mem Reduct 整理内存
- 深度清理：扩展清理系统下载缓存、临时文件与自定义路径
- 系统信息：展示内存占用、C 盘容量与使用率
- 高级功能：休眠开关、分页文件迁移/重置、目录迁移（符号链接）
- 多语言：内置中文/英文切换
- 主题支持：浅色、深色、跟随系统

## 技术栈

- .NET 8
- WinUI 3 (`Microsoft.WindowsAppSDK`)
- C# 12
- 原生 Windows API / 命令行工具（如 `vssadmin`、`powercfg`）

## 项目结构

```text
FluentCleaner/
├─ installer/               # Inno Setup 安装脚本（CI 使用）
├─ src/
│  ├─ Assets/               # 图标与视觉资源
│  ├─ Pages/                # 页面层（主页/高级/更多/设置等）
│  ├─ Services/             # 业务与系统服务
│  ├─ Tools/                # 设置文件（第三方工具需自备）
│  ├─ App.xaml              # 全局资源、应用级样式
│  ├─ MainWindow.xaml       # 主窗口与导航框架
│  └─ FluentCleaner.csproj  # 项目文件
└─ README.md
```

## 环境要求

- Windows 10 17763+（推荐 Windows 11）
- .NET SDK 8.0+
- Visual Studio 2022（含 WinUI 工作负载）或可用的 `dotnet` CLI 环境

## 本地运行

在仓库根目录执行：

```powershell
dotnet restore .\src\FluentCleaner.csproj
dotnet build .\src\FluentCleaner.csproj -c Release
dotnet run --project .\src\FluentCleaner.csproj
```

## 构建发布产物（本地）

自包含文件夹发布（与 CI portable zip 内容一致）：

```powershell
dotnet publish .\src\FluentCleaner.csproj -c Release -r win-x64 --self-contained true -o .\publish\win-x64
```

随后在 Windows 上可用 [Inno Setup](https://jrsoftware.org/isinfo.php) 编译 `installer\FluentCleaner.iss`（需先完成上述 publish，安装包生成在 `installer\setup-output\`）。

## 通过 GitHub Actions 发版

1. 将默认分支推送到 GitHub，并确保 **Settings → Actions → General** 中 Workflow 权限允许写入仓库内容（`contents: write`）。
2. 在 **Actions** 中选择 **Release**，点击 **Run workflow**。
3. 填写 **tag**（例如 `v1.0.0`）。若该 tag 尚不存在，Release 动作通常会在当前工作流提交的 ref 上创建该 tag（具体以 `softprops/action-gh-release` 行为为准）；若你希望 tag 指向特定提交，可先本地 `git tag` 并 `git push origin <tag>` 再运行工作流。
4. 工作流会：`dotnet publish`（win-x64、自包含）、用 Inno 生成 `FluentCleaner-x64-Setup.exe`，并创建 GitHub Release，上传：
   - `FluentCleaner-win-x64-portable.zip`：解压后直接运行 `FluentCleaner.exe`
   - `FluentCleaner-x64-Setup.exe`：安装到 Program Files

发版前请同步更新 [`src/FluentCleaner.csproj`](src/FluentCleaner.csproj) 中的 `<Version>`，与 tag 语义一致。安装程序显示版本由 workflow 传入的 tag（自动去掉前缀 `v`）覆盖 Inno 脚本中的默认版本宏。

**工作流失败时怎么拿日志**：在仓库页打开 **Actions** → 点进失败的那次运行 → 点左侧 **Build** 任务 → 在右侧展开 **Compile installer (ISCC, full log)**（或 **Install Inno Setup** / **Publish** 等红色步骤），把展开后的**全文复制**发出来即可。也可以在该运行页面右上角 **⋯** 菜单选择 **Download log archive**，解压后打开对应的 `.txt`。

## 配置说明

运行时配置文件位于：

- `src/Tools/settings.json`

主要配置项包括：

- 主题模式（浅色/深色/跟随系统）
- 语言（中文/英文）
- 自定义清理路径
- 开机自启与自动清理相关参数

## 重要说明

- 部分操作涉及系统级清理与配置修改，可能需要管理员权限
- 清理系统还原点、迁移分页文件等功能具有不可逆风险，请在确认后使用
- 建议在执行深度清理前关闭占用文件较多的应用

## 开发建议

- 业务逻辑集中在 `src/Services`
- UI 层集中在 `src/Pages` 与 `src/MainWindow.xaml`
- 新功能优先保持“逻辑与 UI 分离”，避免页面代码耦合系统命令细节
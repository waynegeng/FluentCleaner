# FluentCleaner

FluentCleaner 是一个基于 WinUI 3（Windows App SDK）的 Windows 清理与优化工具，使用 .NET 8 开发，界面遵循 Fluent Design 风格。

## 功能概览

- 一键加速：清理常见缓存并触发内存整理流程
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
├─ src/
│  ├─ Assets/               # 图标与视觉资源
│  ├─ Pages/                # 页面层（主页/高级/更多/设置等）
│  ├─ Services/             # 业务与系统服务
│  ├─ Tools/                # 运行时工具与设置文件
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

## 构建发布

```powershell
dotnet publish .\src\FluentCleaner.csproj -c Release -r win-x64 --self-contained true
```

默认输出位于 `src\bin\...`。该目录是编译产物，可随时删除后重新生成，不影响源代码。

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

## 许可证

本项目采用仓库中的 `LICENSE` 许可证文件。

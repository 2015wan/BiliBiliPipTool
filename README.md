# BiliBili PiP Tool

这是一个 Windows 11 WPF 桌面工具原型，用于从一个未最小化的浏览器窗口中裁剪指定区域，并通过 DWM 缩略图显示为置顶小窗。

## 环境要求

- 普通使用：Windows 11，直接下载 Release 里的 `BiliBiliPipTool-win-x64.zip`，解压后运行 `.exe`。
- 自己编译：需要 .NET 8 SDK。
- 使用 Visual Studio 开发：需要 Visual Studio 2022，并安装 `.NET 桌面开发` 工作负载。

## 直接下载使用

如果你只是想使用软件，不需要安装 .NET SDK，也不需要安装 Visual Studio。

1. 打开项目的 GitHub Releases 页面。
2. 下载最新版本里的 `BiliBiliPipTool-win-x64.zip`。
3. 解压压缩包。
4. 双击运行里面的 `BiliBiliPipTool.exe`。

如果 Windows Defender 或浏览器提示“未知发布者”，这是因为当前程序还没有购买代码签名证书。你确认来源是本仓库 Release 后，可以选择允许运行。

## 检查环境是否准备好

请在 Windows 11 的 PowerShell 中执行下面的检查。

### 1. 检查 Windows 版本

```powershell
winver
```

确认弹出的窗口显示为 `Windows 11`。如果是 Windows 10，也可能能运行，但本项目主要按 Windows 11 测试和设计。

也可以用命令查看系统版本：

```powershell
[System.Environment]::OSVersion.Version
```

### 2. 检查 .NET 8 SDK（仅自己编译时需要）

```powershell
dotnet --info
```

确认输出里能看到类似下面的信息：

```text
.NET SDK:
 Version:   8.x.x
```

如果提示 `dotnet 不是内部或外部命令`，说明还没有安装 .NET SDK，或安装后没有重新打开 PowerShell。

也可以只查看已安装的 SDK 列表：

```powershell
dotnet --list-sdks
```

确认列表里至少有一行以 `8.` 开头，例如：

```text
8.0.101 [C:\Program Files\dotnet\sdk]
```

### 3. 检查 Visual Studio 2022（仅用 Visual Studio 开发时需要）

打开 `Visual Studio Installer`，确认已经安装 `Visual Studio 2022`，并且勾选了：

- `.NET 桌面开发`

如果没有安装这个工作负载，打开 `Visual Studio Installer`，点击 `修改`，勾选 `.NET 桌面开发` 后安装。

### 4. 检查 WPF 项目能否还原依赖（仅自己编译时需要）

在项目根目录执行：

```powershell
cd BiliBiliPipTool\BiliBiliPipTool
dotnet restore
```

如果最后显示还原成功，说明 NuGet 依赖可以正常下载。

### 5. 检查能否编译（仅自己编译时需要）

继续执行：

```powershell
dotnet build
```

如果看到类似下面的输出，说明环境已经准备好：

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

如果公司网络拦截 NuGet 下载，可能需要先配置公司代理或让 Visual Studio 使用公司允许的 NuGet 源。

## 编译运行

```powershell
cd BiliBiliPipTool\BiliBiliPipTool
dotnet restore
dotnet build
dotnet run
```

也可以用 Visual Studio 2022 打开 `BiliBiliPipTool.csproj`，按 `F5` 运行。

## 使用流程

1. 打开浏览器播放目标视频，不要最小化浏览器窗口。
2. 启动工具，点击 `开始选取窗口`。
3. 第一次点击浏览器窗口，选中源窗口。
4. 第二次在遮罩层上拖拽框选视频区域。
5. 松开鼠标后生成置顶小窗。

## 快捷键

- `Ctrl + Alt + H`：隐藏小窗并系统静音。
- `Ctrl + Alt + R`：恢复小窗并取消系统静音。
- `Ctrl + Alt + [`：透明度降低 10%。
- `Ctrl + Alt + ]`：透明度提高 10%。
- `Ctrl + Alt + M`：透明度切到 30%。
- `Ctrl + Alt + N`：透明度恢复 100%。
- 鼠标悬停在小窗上滚轮：缩放小窗。

## 已知限制

- 源浏览器窗口被最小化后，DWM 缩略图可能停止更新。
- 当前原型未处理高 DPI 多显示器坐标换算，建议先在单显示器、100% 缩放环境测试。
- 部分浏览器/页面如启用特殊保护或硬件合成策略，DWM 缩略图可能显示异常。

# BiliBili PiP Tool

这是一个 Windows 11 WPF 桌面工具原型，用于从一个未最小化的浏览器窗口中裁剪指定区域，并通过 DWM 缩略图显示为置顶小窗。

## 环境要求

- Windows 11
- .NET 8 SDK
- Visual Studio 2022，安装 `.NET 桌面开发` 工作负载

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

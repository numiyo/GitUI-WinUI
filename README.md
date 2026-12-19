# GitUI-WinUI

GitUI 的 WinUI 3 界面原型，用 Uno Platform 编写，用来评估界面风格。

仓库地址：https://github.com/numiyo/GitUI-WinUI

![仪表盘](screenshots/winui-dashboard.png)

## 这是什么

一个纯视觉的原型，只还原了 GitUI 的仪表盘布局：侧边导航、四张统计卡、近七日提交柱状图、
作者贡献、最近提交列表。字体、圆角、间距都按 WinUI 3 默认风格来，方便和 Java Swing 版本对比。

## 技术栈

- .NET 8
- Uno Platform 5.6（Uno.Sdk）
- WinUI 3 控件与 XAML

## 运行

需要 .NET 8 SDK 和 Windows 10 1809 以上版本：

~~~
dotnet build GitUIWinUI\GitUIWinUI.csproj -c Debug -p:Platform=x64
GitUIWinUI\bin\x64\Debug\net8.0-windows10.0.26100\win-x64\GitUIWinUI.exe
~~~

或使用 .NET 10 及以上版本重新生成模板。

## 说明

- 这是独立的展示项目，正式客户端仍然是 Java Swing 的 GitUI 仓库
- 目标平台模板为 Windows（net8.0-windows10.0.26100），Uno 支持扩展到 Linux 与 macOS
- 界面数据全部为写死的示例值，未接入 Git 或数据库

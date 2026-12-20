# GitUI-WinUI

GitUI 的 WinUI 3 界面原型，用 Uno Platform 编写。

仓库地址：https://github.com/numiyo/GitUI-WinUI

![仪表盘](screenshots/winui-full-dashboard.png)

## 这是什么

一个可点击的多页面原型：还原了 GitUI 全部 10 个功能入口（仪表盘、快速上传、仓库管理、
提交历史、工作区、分支管理、远程同步、README 编辑器、操作日志、设置），并用 WinUI 3
控件重做了界面，用来评估配色与排版。

## 已完成

- 左侧分组导航，点击切换页面并高亮当前项
- 仪表盘：四张统计卡、近七日提交柱状图、作者贡献、最近提交
- 设置页：若叶青 / 炫酷黑 / 冷静白 三套主题即时切换（改色资源并重绘），字号滑块
- README 编辑器：工具栏 + Markdown 源码框 + 预览区
- 其余页面：静态示例数据，结构与功能对齐

![设置](screenshots/winui-settings.png)

## 技术栈

- .NET 8
- Uno Platform 5.6（Uno.Sdk 5.6.54）
- WinUI 3 控件与 XAML

## 运行

需要 .NET 8 SDK，Windows 10 1809 以上：

~~~
dotnet build GitUIWinUI\GitUIWinUI.csproj -c Debug -p:Platform=x64
GitUIWinUI\bin\x64\Debug\net8.0-windows10.0.26100\win-x64\GitUIWinUI.exe
~~~

也可以直接双击根目录的 run.bat。

## 说明

- 这是演示原型：页面数据写死，未接入 Git 与数据库
- 正式客户端仍是 Java Swing 的 GitUI 仓库
- 当前只配置了 windows 目标，Uno 支持扩展到 Linux 与 macOS
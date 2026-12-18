# 晴空之室 · 序曲

**窗边**是默认开场。小龙娘眨一眨眼，目光追随飘过的花瓣。切到**云海**，窗帘拉开，纸飞机掠过远山，小龙娘从云上探头挥手。

开场持续 4.4 秒，在鼠标所在的显示器上全屏播放。点击、轻触、按空格或 Esc 都能跳过。

## 先看一遍

在项目根目录运行以下命令。预览只播放动画，无需安装主题或启动 Codex。

```powershell
pwsh -NoProfile -File .\intro\build.ps1 -Preview -Scene A -Phase day
pwsh -NoProfile -File .\intro\build.ps1 -Preview -Scene B -Phase night
```

使用 64 位 Windows 和 .NET Framework 4.8。脚本调用系统自带的 WPF 编译器，无需 Visual Studio、NuGet 或视频播放器。若使用系统自带的 Windows PowerShell 5.1，先检查本地源码，再用以下命令。此处的执行策略只对本次 PowerShell 进程生效。

```powershell
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\intro\build.ps1 -Preview
```

| 参数 | 选项 |
| --- | --- |
| `-Scene` | `A` 窗边，`B` 云海 |
| `-Phase` | `auto` 跟随本机时间，或指定 `dawn` 晨曦、`day` 白昼、`sunset` 暮色、`night` 星夜 |

自动模式在每天 06:00、09:00、17:00 和 20:00 分别切换到晨曦、白昼、暮色和星夜。

## 给主题添加桌面入口

先按[项目说明](../README.md)安装晴空之室，保留桌面的「晴空之室」快捷方式。需要开场动画时再运行一次安装命令。

```powershell
pwsh -NoProfile -File .\intro\build.ps1 -Install
```

脚本会从原主题的桌面快捷方式读取 Python 解释器的位置。若你已移动原快捷方式，可在安装时指定同一环境里的 `pythonw.exe`。

```powershell
$pythonw = python -I -B -c "import pathlib, sys; print(pathlib.Path(sys.executable).with_name('pythonw.exe'))"
pwsh -NoProfile -File .\intro\build.ps1 -Install -Pythonw $pythonw
```

双击新建的 **晴空之室 · 序曲**，程序会启动已安装的主题并播放窗边版。系统开启高对比度或关闭窗口动画时，此入口会直接启动主题。原主题入口和 Codex 官方入口保留原有行为。

## 构建和移除

只运行 `pwsh -NoProfile -File .\intro\build.ps1` 会在本机生成 `intro\out\SunroomIntro.exe`，并离屏绘制两种场景的四个时段，检查每幅画面均有内容。双击这个文件只会预览。安装脚本不会覆盖已有的同名目录或快捷方式。

如需移除序曲或重新安装，先等开场结束，再移走桌面的「晴空之室 · 序曲」快捷方式和 `%LOCALAPPDATA%\Programs\Sunroom-Overture-Community\SunroomIntro.exe`，确认该目录已空后移除目录。主主题和偏好设置不受影响。

## 来源

窗边插画和小龙娘来自[晴空之室 v0.2.2](https://github.com/sunmy0619/codex-sunroom-theme/tree/v0.2.2)，原角色设计为 ZipZipPipe。代码沿用 [MIT 许可](../LICENSE)，美术及改编画面沿用 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)。请查阅[素材与改动说明](art/README.md)。

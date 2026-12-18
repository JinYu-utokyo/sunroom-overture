<p align="center">
  <img src="docs/showcase/hero.png" width="100%" alt="晴空之室 · 序曲  Sunroom Overture，白昼窗边的小龙娘">
</p>

<p align="center"><strong>给 Windows 版 Codex 添一扇窗，和一只会打盹的小龙娘。</strong></p>
<p align="center">
  <a href="https://github.com/JinYu-utokyo/sunroom-overture/archive/refs/heads/main.zip">下载源码</a>　·　<a href="#快速开始">安装主题</a>　·　<a href="docs/examples.md">示范案例</a>　·　<a href="docs/guide.md">使用手册</a>　·　<a href="#维护与署名">署名与许可</a>
</p>

## 项目介绍

**晴空之室 · 序曲（Sunroom Overture）** 是一款 Windows 版 Codex 陪伴主题。早晨打开项目，窗边的小龙娘看着花瓣飘过。写到深夜，窗外会亮起星星。打字时她跟着光标走，发出消息后她会跳起来，等回复时打个盹。

长对话里，输入框旁的圆环会显示还剩多少上下文。查看代码变更时，最后一条回复下方会为小龙娘留出位置。主题和全屏开场可以分开使用，原来的 Codex 入口照常保留。

本项目由 [JinYu-utokyo](https://github.com/JinYu-utokyo) 维护，改编自 [sunmy0619 的晴空之室 v0.2.2](https://github.com/sunmy0619/codex-sunroom-theme/tree/v0.2.2)。原角色设计为 **ZipZipPipe**。这是独立的社区项目。

## 示范案例

### 选一个喜欢的开场

| A · 窗边，白昼 | B · 云海，星夜 |
| :---: | :---: |
| ![窗边版动态预览，小龙娘眨眼追随花瓣](docs/showcase/A-day.webp) | ![云海版动态预览，纸飞机飞过夜空，小龙娘挥手](docs/showcase/B-night.webp) |
| 默认开场 · 目光跟着花瓣移动 | 可选预览 · 从云上探头挥手 |

两段动图均为实际开场的缩小版，每段约 4.4 秒。[直接试播](#试播开场) 无需先安装主题。

### 看一次代码审查

在 Codex 打开这份源码，发送下面的提示词。

> 请只读检查 `contextmeter.js` 和 `room.css`。上下文占用从 89% 变成 90% 时，哪些元素会变色？请列出对应文件和判断条件。

| 等待当前对话的读数 | 已用 89% | 已用 90% |
| :---: | :---: | :---: |
| ![显示等待更新](docs/showcase/pending.png) | ![蓝色圆环和百分比](docs/showcase/normal.png) | ![琥珀色圆环和百分比](docs/showcase/limit.png) |

**读数来自当前本地对话。** 提示词用于检查代码，实际用量由 Codex 报告。下图用合成数据演示临界值，剩余 12.8k 指当前上下文窗口的容量。

![白昼主题中 90% 琥珀色读数和小龙娘上方的文件卡片](docs/showcase/usage.png)

<details>
<summary>展开查看夜间主题与正常用量示例</summary>

![夜间主题里的小龙娘和上下文条](docs/showcase/room.png)

</details>

<sub>界面截图由主题源码在离线页面渲染，内容均为演示数据。查看 [完整案例与复现步骤](docs/examples.md)。</sub>

## 输入框边的变化

| 在哪里 | 有什么变化 |
| --- | --- |
| 输入框上沿 | 小龙娘放大到原来的 2.5 倍。末条回复下方自动留白，窄窗口会缩小角色与间距。 |
| 工具栏 | 新对话先显示「等待更新」。确认当前本地聊天后再填写数字，切换时清空旧读数。占用达到 90% 时圆环变成琥珀色。 |
| 晴空之室设置 | 在「房间」里选择简略、详细或关闭。在「小龙娘」里选择跟随光标、固定位置或关闭角色。 |
| 独立入口 | 窗边与云海两套 4.4 秒动画，按本地时间换光。鼠标点击、触摸、空格和 Esc 都可以跳过。 |

## 快速开始

准备 Windows、微软商店版 Codex 和带有 `pythonw.exe` 的 Python 3.11 或更高版本。[下载源码 ZIP](https://github.com/JinYu-utokyo/sunroom-overture/archive/refs/heads/main.zip) 并解压，在能看到 `manage.py` 的目录打开 PowerShell。

先检查项目和本机环境。

```powershell
python -B tools/verify_package.py
python -B manage.py check
```

保存工作，从系统托盘完全退出 Codex，再安装主题。

```powershell
python -B manage.py install
```

双击桌面的 **晴空之室**。原来的 Codex 图标仍然可用。这个版本与上游共用 `%LOCALAPPDATA%\SunroomCandidate`。已经安装原版时，安装器会检查现有文件并在升级前保留回退副本。若提示本地文件发生变化，请先备份并核对改动。

> 独立启动器在运行时为客户端加载外观脚本，不改写 Codex 的安装文件。上下文功能会读取已识别的本机对话的用量记录，无法识别时保留占位。悄悄话默认关闭，启用前请阅读[权限与隐私说明](docs/guide.md#权限隐私和悄悄话)。

## 试播开场

![云海版的晨曦、白昼、暮色和星夜](docs/showcase/four-scenes.png)

**A 窗边**是默认开场，小龙娘眨眼看着飘过去的花瓣。**B 云海**里，一架纸飞机飞过山谷。下列命令只预览动画，可以在安装主题之前运行。

```powershell
pwsh -NoProfile -File .\intro\build.ps1 -Preview -Scene A -Phase day
pwsh -NoProfile -File .\intro\build.ps1 -Preview -Scene B -Phase night
```

如果喜欢开场，安装主主题后再运行下面的命令。桌面会多出 **晴空之室 · 序曲**。

```powershell
pwsh -NoProfile -File .\intro\build.ps1 -Install
```

开场需要 64 位 Windows 和 .NET Framework 4.8。没有 PowerShell 7 时，请参阅 [Windows PowerShell 5.1 用法和动画移除方法](intro/README.md)。编译在本机完成，源代码包不含可执行文件。

## 切回原界面

从托盘退出 Codex 后，双击原来的 Codex 图标即可。若要撤销一次主题升级或移除主题，在源码目录中按需选择一条命令。

| 目标 | PowerShell 命令 |
| --- | --- |
| 恢复安装器保留的上一版 | `python -B manage.py rollback` |
| 卸载主题，保留个人偏好和自选窗景 | `python -B manage.py uninstall` |

## 维护与署名

- 上游项目 [晴空之室](https://github.com/sunmy0619/codex-sunroom-theme) 由 **sunmy0619** 发布。本仓库保留 [MIT 许可证](LICENSE) 和上游版权声明。原版本基线为 [9463e59](https://github.com/sunmy0619/codex-sunroom-theme/commit/9463e5994bdfc56957b2260d00f8d9ea58f7d208)。
- 原角色设计 **ZipZipPipe**。原角色相关美术、动画改编与展示图按 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.zh-hans) 共享。转载与改编请署名、注明变更、限非商业用途并以相同许可分享。[美术署名](art-license.txt) · [动画素材](intro/art/README.md)
- 字体和其他资源分别遵守各自许可。[字体说明](sunroom-fonts-notice.txt) · [第三方资源](third-party.md) · [开发与验证](docs/development.md)

<details>
<summary>English quick start</summary>

Sunroom Overture is an independent Windows desktop theme derived from [Sunroom](https://github.com/sunmy0619/codex-sunroom-theme). It adds two optional WPF intros, a larger companion and a context indicator that stays visible while usage is pending. The artwork is non-commercial and share-alike. See the credits above.

Extract the source archive and run `python -B tools/verify_package.py` and `python -B manage.py check`. Quit Codex from the system tray, run `python -B manage.py install`, then use the new desktop shortcut. See the [intro guide](intro/README.md) for a standalone preview. The original Codex shortcut remains available.

</details>

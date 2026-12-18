<p align="center">
  <img src="docs/showcase/hero.png" width="100%" alt="晴空之室 · 序曲  Sunroom Overture，白昼窗边的小龙娘">
</p>

<p align="center"><strong>给 Windows 版 Codex 加一扇窗，和一只会打盹的小龙娘。</strong></p>
<p align="center">
  <a href="#快速开始">安装主题</a>　·　<a href="#试播开场">试播开场</a>　·　<a href="docs/guide.md">使用手册</a>　·　<a href="CHANGELOG.md">更新记录</a>　·　<a href="#维护与署名">署名与许可</a>
</p>

小龙娘趴在输入框边，跟着光标移动。发出消息，她会跳起来，等回复时打个盹，工作结束再伸个懒腰。

这是基于 [sunmy0619 的晴空之室 v0.2.2](https://github.com/sunmy0619/codex-sunroom-theme/tree/v0.2.2) 的独立社区改编，原角色由 **ZipZipPipe** 设计。项目与 OpenAI 和上游作者均无官方隶属关系。

![夜间主题里的小龙娘和上下文条](docs/showcase/room.png)

<sub>使用主题源码在离线测试页面渲染。对话、按钮和用量数字均为演示数据。</sub>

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
# 晴空之室 · 序曲｜示范案例

[返回项目首页](../README.md)　·　[主题安装](../README.md#快速开始)　·　[动画入口](../intro/README.md)　·　[设置手册](guide.md)

## 01　先试播，再决定要不要装

准备 64 位 Windows 和 .NET Framework 4.8。在项目根目录打开 PowerShell 7，任选一条命令。预览不会启动 Codex。

**白昼的窗边**。看小龙娘眨眼，视线跟着花瓣移动。

```powershell
pwsh -NoProfile -File .\intro\build.ps1 -Preview -Scene A -Phase day
```

![白昼窗边开场](showcase/A-day.webp)

**星夜的云海**。等纸飞机掠过山谷，再看小龙娘从云里探出头。

```powershell
pwsh -NoProfile -File .\intro\build.ps1 -Preview -Scene B -Phase night
```

![星夜云海开场](showcase/B-night.webp)

将 `-Phase` 改为 `auto` 就会按本机时间选光色。动画播放时按空格或 Esc 即可跳过。两段动图会循环播放，桌面版每次启动只播放一遍。安装后的序曲入口默认使用 A 窗边版。

## 02　审查一次界面改动

在 Codex 中打开本仓库，进入「晴空之室设置 → 房间」，把「上下文占用」设为「详细」后保存。新建本地对话，粘贴下面这段话。

> 请只读检查 `contextmeter.js`、`room.css` 和 `room.js`。当上下文占用从 89% 增到 90% 时，哪些元素会变色？切换到一个尚未识别的新对话时，上一条对话的数字会保留吗？请用文件名和判断条件解释，先不要修改文件。

**可以用下面三点核对回答。**

1. [contextmeter.js](../contextmeter.js) 用未取整的占用比例判断是否达到 90%，同时把显示百分比四舍五入为整数。临近边界时，显示的数字可能先变成 90%。
2. [room.css](../room.css) 根据 `data-near-limit` 调整圆环和百分比的颜色，浅色与深色背景分别使用两种琥珀色。
3. [room.js](../room.js) 和 [contextmeter.js](../contextmeter.js) 在对话切换或失去对话标识时清除旧值。占位状态仍可见，待识别后再显示数字。

![文件卡片、操作区与 90% 用量提示](showcase/usage.png)

这里的对话和用量由离线测试页模拟。实际使用时，提问不会把上下文调成指定比例。

## 03　读懂长对话的剩余空间

下面用容量为 128,000 个 token 的窗口演示。把鼠标停在圆环上，或者用 Tab 键聚焦，可以查看准确读数和等待原因。

| 界面 | 如何理解 |
| --- | --- |
| ![尚未识别到新会话](showcase/pending.png) | 等待本地对话标识或最新用量，旧数字已清空。 |
| ![占用 89%](showcase/normal.png) | 已用 113,920，剩余 14,080。 |
| ![占用 90%](showcase/limit.png) | 已用 115,200，剩余 12,800。圆环和百分比变为琥珀色。 |

如果你准备换到新对话继续写代码，可以先让 Codex 留一段接力说明。

> 请整理一份可以直接贴进新对话的交接说明。保留目标、已经修改的文件、通过和未通过的测试、下一步操作。请省略账号、密钥和与任务无关的个人路径。

## 04　把小龙娘放在不挡字的位置

在「晴空之室设置 → 小龙娘」里选「跟随光标」。在输入框里移动鼠标或用方向键移动光标，观察角色沿上沿移动。查看回复底部时，文件卡片和操作栏应留在她的头顶上方。

![夜间主题的输入框、角色与常驻用量条](showcase/room.png)

习惯用鼠标选中回复文字时，可以改为「靠右」。想保留数字、隐藏角色时，单独关掉输入框上的小龙娘即可。

---

动画和角色改编自 [sunmy0619 的晴空之室](https://github.com/sunmy0619/codex-sunroom-theme)，原角色设计 ZipZipPipe。展示图沿用 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.zh-hans)。[完整署名](../third-party.md)

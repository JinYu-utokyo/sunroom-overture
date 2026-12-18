# 开发与验证

本项目保留上游的运行目录和安装器。源码包另含动画工程，主题和开场可以分别构建、测试。

## 关键文件

| 位置 | 职责 |
| --- | --- |
| `room.js`、`room.css` | 对话布局、小龙娘定位、最后一条消息的留白与明暗配色 |
| `minipet.js`、`minipet.css` | 角色状态和动作图集 |
| `contextmeter.js`、`contextusage.py` | 输入框用量提示、本地记录读取 |
| `fonts.js`、`fonts.css` | 设置面板与外观选项 |
| `intro/` | WPF 入场动画、桌面入口构建脚本和必要素材 |
| `runtime.json` | 安装器允许复制的文件及 SHA-256 校验值 |

## 在 Windows 上验证

使用 Python 3.11 或更高版本。以下测试使用临时目录，渲染测试在独立的无头 Edge 页面中使用合成对话。调整浏览器路径以匹配本机安装位置。

```powershell
python -B tools/verify_package.py
python -B tests/context_check.py
python -B tests/startup_check.py
python -B tests/whisper_check.py
python -B tests/install_check.py
python -B tests/smoke.py --edge "C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
pwsh -NoProfile -File .\intro\build.ps1
```

最后一条命令编译动画并检查两套场景的四个时段，不创建快捷方式。构建输出位于 `intro/out/`。

修改运行文件时，先审阅差异，再按文件的实际字节更新 `runtime.json` 里对应的 SHA-256。仓库用 `.gitattributes` 保留原始换行符。不要用本机安装目录直接覆盖源码，也不要提交自定义偏好、用户日志、会话文件、密钥、快捷方式或旧版备份。

## 提交问题

说明 Windows 和 Codex 版本、使用的入口、窗口大小及复现步骤。如果附图，请先遮挡聊天内容、个人文件路径和账号信息。

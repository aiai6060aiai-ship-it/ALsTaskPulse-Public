# ALsTaskPulse 素材许可

© ALsTaskPulse。项目中有权许可的图片和代码分别按以下条件提供。素材以仓库中的文件路径为准。

## 图片 · CC BY 4.0

| 文件 | 内容 |
| --- | --- |
| `src/Assets/Skins/*.png`、`src/Assets/Skins/Banners/*.png` | 皮肤插画、动画帧、装饰、徽章及面板 |
| `src/Assets/Logo44.png`、`Logo50.png`、`Logo150.png` 和同目录的 `Pulse.ico` | 应用图标的美术作品 |
| `docs/images/overview.png`、`history.png`、`skins.png` | 项目演示截图中由项目方享有权利的部分 |

上述图片采用 [知识共享署名 4.0 国际许可协议](https://creativecommons.org/licenses/by/4.0/deed.zh-hans)（SPDX `CC-BY-4.0`）。可复制、改编、单独分发及商用。请保留适用的署名、版权和许可信息，提供许可链接。在合理可行的情况下注明原作品来源，标明所做的修改并保留先前的修改说明。详见[协议全文](licenses/CC-BY-4.0.txt)。

署名可按下面的示例填写。请按使用情况调整版本、路径和修改说明，若取得原作品时附有公开链接，请一并保留。

> ALsTaskPulse，赤羽骑士图标，取自 ALsTaskPulse 1.6.35 的 src/Assets/Skins/Knight.png。© ALsTaskPulse，CC BY 4.0（https://creativecommons.org/licenses/by/4.0/）。已裁切并缩放。

部分插画使用 AI 辅助生成，结合项目设计、切图、分层和程序绘制完成。演示截图使用虚构的任务和项目数据。许可仅及于项目方有权许可的内容，第三方标识、系统字体、第三方软件和其他权利仍分别适用其原条件。标识作为商标的使用请参阅[品牌说明](TRADEMARKS.md)。

## 计时字体和绘制代码 · MPL-2.0

- `src/Assets/PulseGrid.ttf` 是随附的 Pulse Grid 计时字体，其可修改源码为 `tools/PulseGrid.py`。两者均按 [MPL-2.0](LICENSE) 发布。安装 Python 和 fontTools 后，可在源码根目录运行 `python tools/PulseGrid.py` 重新生成。
- 生成图标的 `tools/Icons.ps1`、绘制皮肤及动画的 C#、XAML 和测试代码采用 MPL-2.0。上述 CC BY 4.0 授权适用于列出的成品图片。
- 应用按名称调用设备已有的界面字体。仓库未提供 Windows 字体文件。请勿将本项目许可理解为对应字体软件的再分发许可。

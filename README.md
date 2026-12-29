# ALsTaskPulse

在 Windows 桌面边缘查看 Codex 任务进度、待回复请求和完成提醒。单击任务就能回到对应的聊天。

## 下载与安装

**[下载 1.6.36 EXE 安装版（推荐）](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/ALsTaskPulse-1.6.36-win-x64-Setup.exe)**　·　[便携版 ZIP](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/ALsTaskPulse-1.6.36-win-x64-portable.zip)　·　[MSIX 安装版](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/ALsTaskPulse_1.6.36_x64.msix)　·　[全部发行文件](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/latest)

支持 64 位（x64）Windows 10（内部版本 19041 及以上）和 Windows 11。请先安装 Codex 桌面版并完成一次本地聊天。三种版本均内置 100 款皮肤和 .NET 运行时，任选一种即可。

### EXE 安装版（推荐）

1. 下载 [ALsTaskPulse-1.6.36-win-x64-Setup.exe](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/ALsTaskPulse-1.6.36-win-x64-Setup.exe)。如果已有 ALsTaskPulse 正在运行，请先从系统托盘退出。
2. 双击安装包，阅读并同意随附微软组件的使用条款，选择是否创建桌面快捷方式，点击「安装」。仅为当前用户安装，无需管理员权限或导入证书。
3. 完成后启动程序，也可以从开始菜单打开 `ALsTaskPulse (EXE)`。没有活动任务时，可右键单击系统托盘图标打开设置。

EXE 安装版与便携版都通过 Codex 本地记录追踪任务和显示提醒。需要额外监听 Windows 系统通知时，请选 MSIX 版。

安装目录为 `%LOCALAPPDATA%\Programs\ALsTaskPulse`。更新时先退出程序，再运行新版安装包。可从 Windows「设置」中的应用列表卸载 EXE 版，个人设置和任务标记会保留。

**校验安装包**　EXE 安装包未做数字签名，Windows 可能提示「未知发布者」或显示 SmartScreen 警告。请确认来自本仓库，在下载目录中运行以下 PowerShell 命令，与 [EXE 的 SHA-256 校验文件](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/ALsTaskPulse-1.6.36-win-x64-Setup.exe.sha256) 比对。若不一致，请勿运行。

```powershell
Get-FileHash .\ALsTaskPulse-1.6.36-win-x64-Setup.exe -Algorithm SHA256
```

[旧版 1.6.35 的下载与校验清单](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/tag/v1.6.35)仍可获取。

使用随附的微软组件前，请阅读并确认同意[适用的组件许可条款](THIRD_PARTY_NOTICES.md)。

### 便携版 ZIP

完整解压 ZIP，打开 `ALsTaskPulse` 文件夹，双击 `ALsTaskPulse.exe`。请保留同目录的 `Legal` 文件夹。便携版无需安装或导入证书。

### MSIX 安装版

如需 Windows 通知监听，选择 MSIX 版并在设置中开启。每个版本使用独立的自签名证书，Windows 可能提示发布者不受信任。升级时也请使用与安装包版本一致的证书。

1. 将上方的 MSIX 安装包和[配套证书 `ALsTaskPulse.cer`](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/ALsTaskPulse.cer)下载到同一文件夹。
2. 在该文件夹打开 PowerShell，运行以下命令，逐项对照 [SHA-256 校验清单](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/SHA256SUMS.txt)。如果校验值不一致，请停止安装。

   ```powershell
   Get-FileHash .\ALsTaskPulse_1.6.36_x64.msix, .\ALsTaskPulse.cer |
       Format-List Path, Hash
   ```

3. **仅在信任发布者且校验通过后**，双击 `ALsTaskPulse.cer`，选择「安装证书」→「本地计算机」。
4. 选择「将所有的证书都放入下列存储」→「浏览」→「受信任人（Trusted People）」，完成导入。请勿选择「受信任的根证书颁发机构」。详见[微软证书说明](https://learn.microsoft.com/zh-cn/windows/msix/app-installer/troubleshoot-appinstaller-issues#trusted-certificates)。
5. 双击 `ALsTaskPulse_1.6.36_x64.msix`，选择「安装」，然后从开始菜单打开 ALsTaskPulse。

### 首次启动

没有活动任务时，面板可能隐藏在屏幕边缘。右键单击系统托盘里的脉冲图标，可以把面板移回主屏幕，也可以打开历史聊天、设置或皮肤管理。程序默认随 Windows 登录启动，可在设置中关闭。

<p align="center">
  <img src="docs/images/overview.png" width="700" alt="浅色和深色面板中的运行任务、待回复请求和已完成的未读结果">
</p>

## 日常操作

| 想做什么 | 操作 |
| --- | --- |
| 回到任务 | 单击任务、完成通知或未读结果 |
| 暂时收起面板 | 右键标题或空白区域，再悬停展开 |
| 调整位置和顺序 | 拖动标题栏切换停靠位置，拖动运行中的任务行排序 |
| 处理未读结果 | 右键完成通知或未读行，默认同步 Codex 已读。也可在设置中选择「仅收起，保留 Codex 未读」 |
| 查看失败任务 | 右键浮动通知只关闭通知。右键列表中的失败行可清除该轮记录 |
| 找回历史聊天 | 点击回转时钟，按项目或标题搜索。点击星标收藏聊天，点击图钉置顶项目 |
| 调整外观 | 打开齿轮设置，预览皮肤、开合动效和贴边图标，保存后生效 |

「已处理」只收起提醒。申请权限、答复问题仍在 Codex 中完成。

**[下载 44 秒演示视频](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.35/ALsTaskPulse-1.6.35-demo-2K60.mp4)**（MP4，2K 60 帧，纯音乐）　片中使用 1.6.35 版，内置 113 款皮肤。1.6.36 版内置 100 款。

### 皮肤与历史记录

内置 **100 款皮肤**，分为简约（3）、插画（13）、中世纪（34）、小丑（8）、漫游（24）和太空（18）六类。每款皮肤都可以单独搭配开合动效，在预览中切换任务状态。

首次使用时，皮肤管理显示「全部 100」。升级会保留你之前隐藏或永久删除的皮肤设置，因此可选数量可能少于 100。旧版选中的皮肤若已下架，程序会自动选择一款可用皮肤。

<p align="center">
  <img src="docs/images/skins.png" width="60%" alt="皮肤管理窗口及任务预览">
  <img src="docs/images/history.png" width="34%" alt="历史聊天列表与收藏星标">
</p>

截图使用虚构的项目和任务。历史窗口按本机最近活动排序，包含首次启动本工具前的会话。已归档的聊天和内部子任务不会显示。

## 数据与权限

本项目是独立开发的辅助工具，依赖本机 Codex 的数据格式和聊天跳转协议。

- **本地读取。** 默认从 `%USERPROFILE%\.codex` 读取会话索引、轮次、已读回执和活动状态。已设置 `CODEX_HOME` 时优先使用该目录。程序以只读方式查询 SQLite，在库内判断提问与回复状态，按需读取本地项目分配。历史搜索只匹配标题和项目名。
- **已读同步。** 在同步模式中右键处理完成结果时，程序通过本机 Codex 的 `app-server` 请求更新对应轮次的已读状态。同步失败时保留本地标记。浏览历史列表不会批量更改已读状态。
- **本地保存。** `%LOCALAPPDATA%\ALsTaskPulse` 下的 `settings.json` 保存偏好，`tracking.json` 保存任务与提醒标识，`history-marks.json` 保存收藏和置顶项目。项目标识可能含本机路径。报告问题时请隐藏聊天标题、目录、账号和标识符，避免附上原始配置、数据库或日志。
- **通知监听。** EXE 安装版和便携版依靠本地记录。MSIX 版可在设置中另行开启 Windows 通知监听，默认关闭。该系统权限覆盖多个应用，程序按 Codex 包身份筛选，不保存通知正文。关闭此项后仍可使用本地追踪。
- **兼容性。** Codex 更新后，本地数据格式或接口可能变化。如果提醒延迟、遗漏或状态不一致，请在 Codex 中确认任务进度。

## 构建与测试

如从源码运行，准备好 **.NET 10 SDK** 和 **PowerShell 7.4 或更高版本**。在项目根目录打开 PowerShell，执行以下命令。

```powershell
.\build.ps1 -SkipPackage
.\artifacts\1.6.36\ALsTaskPulse.exe
```

第一行还原依赖、运行基础测试并生成自包含的便携版。第二行启动程序。第一次构建需要从 NuGet 获取依赖，已缓存依赖的环境可以使用 `.\build.ps1 -Offline -SkipPackage`。

| 内容 | 命令 |
| --- | --- |
| 构建便携版并运行基础测试 | `.\build.ps1 -SkipPackage` |
| 增加桌面交互测试 | `.\build.ps1 -SkipPackage -TestWindows` |
| 构建便携版和 MSIX | `.\build.ps1` |
| 核对本地 MSIX 签名和文件块 | `.\tools\Verify.ps1` |
| 编译独立动效预览工具 | `dotnet build .\preview\PulsePreview.csproj -c Release` |

构建输出位于 `artifacts\1.6.36`。桌面交互测试会创建临时窗口，请在可交互的 Windows 桌面运行。打包脚本首次使用时会下载指定版本的 Windows SDK 构建工具。每次打包都生成临时签名密钥和新的自签名证书，脚本不会为系统添加信任。一般使用可直接构建便携版。

主程序在 [src](src/)，测试在 [tests](tests/)，独立动效预览在 [preview](preview/)，其中四套示例配色只用于演示动效，不计入主程序的皮肤数量。[构建脚本](build.ps1) 使用 [打包清单](package/AppxManifest.xml) 中的版本号。

## 支持作者

如果它帮你少切了几次窗口，可以[在爱发电支持作者](https://www.ifdian.net/a/AL1001)。设置底部的「去爱发电打赏」也会用默认浏览器打开同一主页。

## 许可与分发

| 内容 | 使用条件 |
| --- | --- |
| 程序源码、测试、预览、构建脚本、计时字体及自有说明文字 | [Mozilla Public License 2.0](LICENSE) |
| 项目皮肤图片、应用图标美术及演示截图 | [CC BY 4.0 和署名示例](ASSETS.md) |
| 项目名称、标识和第三方品牌 | [品牌说明](TRADEMARKS.md) |
| SQLite、.NET 和 Windows SDK 等第三方组件 | [第三方声明与完整许可文本](THIRD_PARTY_NOTICES.md) |

代码允许商用。向他人分发可执行文件时，应让接收者能取得对应的 MPL 覆盖源码，并保留适用的法律声明。图片可以单独使用、改编和商用，须依协议署名。爱发电打赏完全自愿。

### 取得源码和查阅声明

应用的 1.6.36 源码包为 [`ALsTaskPulse-1.6.36-source.zip`](https://github.com/aiai6060aiai-ship-it/ALsTaskPulse-Public/releases/download/v1.6.36/ALsTaskPulse-1.6.36-source.zip)。获取方式见 [SOURCE.md](SOURCE.md)。在程序托盘菜单中选择「许可与源码」，或运行 `ALsTaskPulse.exe --licenses`，可以离线查看许可和第三方声明。

### 制作 EXE 安装包

使用当前分支中的 [打包脚本](tools/Build-Setup.ps1) 和 [安装向导配置](package/ALsTaskPulse.iss)。这两个文件在 1.6.36 首次发布后补充，原版源码 ZIP 和标签保持不变。

准备 [Inno Setup 7.1.1](https://jrsoftware.org/isdl.php)，将 `ISCC.exe` 所在目录加入 PATH，或通过 `-Compiler` 指定其完整路径。把本版便携 ZIP 放在项目根目录，在 PowerShell 7.4 或更高版本中执行以下命令。

```powershell
.\tools\Build-Setup.ps1 -PortableZip .\ALsTaskPulse-1.6.36-win-x64-portable.zip -Sha256 e31c1336424c7c4317f57f411c5d8062a9af3c932a46925805e0e045c79fbc2f
```

脚本检查输入 ZIP 的 SHA-256、主程序版本及许可文件清单，在 `artifacts\1.6.36` 下生成 EXE 和独立的 `.sha256` 文件。打包其他构建时，请使用对应的便携 ZIP 和已核实的 SHA-256。安装器采用 [Inno Setup](https://jrsoftware.org/) 制作，其许可原文随附在安装目录的 `Legal\licenses\Inno-Setup.txt`。

### 制作发行包

- 便携版请一同分发 `ALsTaskPulse.exe` 和构建输出里的 `Legal` 文件夹。MSIX 在签名之前就已将这组文件打包。
- 在同一交付目录或同一版本的发布附件中提供对应的源码 ZIP。构建脚本不会自动搜集或发布工作区文件。分发修改版时请准备与改动相符的源码，更新版本、取得方式和第三方组件说明。
- 自包含版本附带的部分微软组件有独立许可条件。请在发布渠道落实适用的分销及最终用户条款，并按[第三方声明](THIRD_PARTY_NOTICES.md)核对随包材料。

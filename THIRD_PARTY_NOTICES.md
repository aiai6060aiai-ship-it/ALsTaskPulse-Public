# ALsTaskPulse 第三方软件声明

本清单覆盖 ALsTaskPulse 1.6.36 的 Windows x64 构建。源码包通过项目文件引用依赖，编译时由开发者环境获取。自包含的 EXE 和 MSIX 含有运行时组件。各项第三方许可仅适用于相应组件，授权范围以原文为准。

## 数据库

### Microsoft.Data.Sqlite 和 Microsoft.Data.Sqlite.Core

[Microsoft.Data.Sqlite 10.0.0](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.0) 与 [Microsoft.Data.Sqlite.Core 10.0.0](https://www.nuget.org/packages/Microsoft.Data.Sqlite.Core/10.0.0) 提供托管 SQLite 接口，包含 Microsoft.Data.Sqlite.dll。

Copyright (c) .NET Foundation and Contributors. All rights reserved.

© Microsoft Corporation. All rights reserved.

适用 [MIT 许可全文](licenses/DotNet-MIT.txt)。与运行库共用相同的 MIT 正文。参见 [EF Core 上游许可](https://github.com/dotnet/efcore/blob/v10.0.0/LICENSE.txt)。

### SQLitePCLRaw

以下四个包来自 [SQLitePCL.raw](https://github.com/ericsink/SQLitePCL.raw)，作者 Eric Sink，均采用 [Apache License 2.0](licenses/Apache-2.0.txt)。

| 程序包 | 版本 | 版权声明 |
| --- | --- | --- |
| SQLitePCLRaw.bundle_e_sqlite3 | 3.0.5 | Copyright 2014-2026 SourceGear, LLC |
| SQLitePCLRaw.config.e_sqlite3 | 3.0.5 | Copyright 2014-2026 SourceGear, LLC |
| SQLitePCLRaw.core | 3.0.5 | Copyright 2014-2025 SourceGear, LLC |
| SQLitePCLRaw.provider.e_sqlite3 | 3.0.5 | Copyright 2014-2025 SourceGear, LLC |

对应文件为 SQLitePCLRaw.batteries_v2.dll、SQLitePCLRaw.core.dll 和 SQLitePCLRaw.provider.e_sqlite3.dll。项目使用 NuGet 提供的组件，未修改上游源码。

### SQLite

[SQLite 3.55.0](https://www.nuget.org/packages/SQLite/3.55.0) 提供原生 e_sqlite3.dll。SQLite 引擎由其作者贡献至公有领域。见[包内声明](licenses/SQLite-Public-Domain.txt)和 [SQLite 官方版权说明](https://www.sqlite.org/copyright.html)。NuGet 包元数据另列 Copyright 2014-2026 SourceGear, LLC。

## Windows 桌面运行时

本次核查的自包含构建使用 Microsoft.NETCore.App.Runtime.win-x64 和 Microsoft.WindowsDesktop.App.Runtime.win-x64 10.0.14。其他补丁版本的构建应依实际随附组件核对许可。

Copyright (c) .NET Foundation and Contributors. All rights reserved.

© Microsoft Corporation. All rights reserved.

- 自由软件部分见 [.NET MIT 许可](licenses/DotNet-MIT.txt)。运行库所含第三方代码的声明见 [.NET Runtime](licenses/DotNet-Third-Party-Notices.txt)、[WPF](licenses/WPF-Third-Party-Notices.txt) 和 [Windows Forms](licenses/WinForms-Third-Party-Notices.txt)。
- 按 [.NET 在 Windows 上的许可对照](https://github.com/dotnet/core/blob/main/license-information-windows.md)，coreclr.dll、单文件程序中的相关运行库、PresentationNative_cor3.dll、vcruntime140_cor3.dll、wpfgfx_cor3.dll 等适用 [Microsoft .NET Library 条款](licenses/Microsoft-NET-Library.txt)。另见[微软在线条款](https://dotnet.microsoft.com/en-us/dotnet_library_license.htm)。
- WPF 所用 D3DCompiler_47_cor3.dll 受 [Windows SDK 许可](licenses/Microsoft-Windows-SDK.txt) 约束。

### Windows SDK 和 WinRT

[Microsoft.Windows.SDK.NET.Ref 10.0.19041.57](https://www.nuget.org/packages/Microsoft.Windows.SDK.NET.Ref/10.0.19041.57) 提供 Microsoft.Windows.SDK.NET.dll 和 WinRT.Runtime.dll，用于调用 Windows API。两者按 [Windows SDK 再分发清单](https://learn.microsoft.com/en-us/legal/windows-sdk/redist) 的 Microsoft.Windows.SDK.NET.Ref 条目原样随应用使用。另附 [C#/WinRT 项目 MIT 声明](licenses/CsWinRT-MIT.txt)。

Copyright (c) Microsoft Corporation. All rights reserved.

涉及微软专有组件时，请阅读 [Windows SDK 条款](https://learn.microsoft.com/en-us/legal/windows-sdk/license) 和适用的 .NET Library 条款。再分发者应保留相关法律声明，将这些组件作为应用的一部分分发，并确保分销者及外部最终用户接受满足相应保护要求的条款。项目代码的 MPL-2.0 和图片的 CC BY 4.0 不替代这些组件的许可。

## 构建工具与设备资源

- 构建使用 .NET SDK 和 PowerShell。MSIX 打包脚本使用 [Microsoft.Windows.SDK.BuildTools 10.0.26100.9457](https://www.nuget.org/packages/Microsoft.Windows.SDK.BuildTools/10.0.26100.9457) 中的 MakeAppx 和 SignTool。仅供构建使用，SDK 工具本身未作为应用组件打包。
- 重新生成 Pulse Grid 字体时可使用 Python 与 [fontTools](https://fonttools.readthedocs.io/en/latest/)（MIT）。项目提供生成脚本，不捆绑 Python 或 fontTools。
- 应用按名称调用设备上的 Segoe UI、Segoe Fluent Icons、Segoe MDL2 Assets、Microsoft YaHei UI 等可用字体。除项目的 Pulse Grid 外未附带字体文件。参见 [Microsoft 字体再分发说明](https://learn.microsoft.com/en-us/typography/fonts/font-faq)。
- Codex 客户端由用户另行安装。相关品牌说明见 [TRADEMARKS.md](TRADEMARKS.md)。

## 再发布核对

本清单依据源码中的项目引用、NuGet 包元数据、本次构建的 project.assets.json 和 ALsTaskPulse.deps.json 编制。更换版本或发布架构时，请按实际依赖更新本清单和随附原文。保留本清单、适用的许可证、版权与第三方告知文件，并随版本提供对应源码的取得方式。

# 应龙工具箱（YingLong Toolbox）

面向 Windows 10（19041+）和 Windows 11 x64 的本地系统工具箱。界面使用 WinUI 3，系统能力由 Rust 内核提供，外壳、后台服务与内核通过冻结的 `YL_*` C 导出契约对接。

> **开源版本说明：**开源首发版本为 `1.0.0`，当前版本为 `1.1.0`。1.1.0 主要完成界面主题、页签、滚动条、三语和导航布局的全面适配，并修复左侧导航折叠按钮位置。品牌资源、主题修复、中英安装器基础逻辑、图标修复和卸载清理等改动已从黄金主线回填，但开源线不把产品版本号同步为黄金线的 `2.2.0`；契约 ABI 版本独立维护为 `100`。

## 功能概览

应龙工具箱把常用 Windows 维护操作集中到统一界面，主要包括：

- 系统体检、报告导出、DNS / 网络缓存等快捷修复；
- 电源、重启、休眠、锁屏和常用系统入口；
- 桌面图标、代理、hosts、DNS、网络诊断等工具；
- 常用设置、隐私选项和 Windows 更新辅助；
- 硬件信息、电池报告和重装软件清单；
- 开机启动项、服务、计划任务、还原点、进程与连接管理；
- 倒计时、托盘菜单、全局热键等快捷功能；
- 设置页六分类卡片（窗口与主题、导航与排序、文字与语言、备份与维护、开机自动启动、关于），以及窗口材质、窗口着色、托盘图标颜色、外观、主题五个横向子页。

不同功能需要的权限不同；涉及系统设置、服务、更新、还原点或进程结束的操作，会通过 UAC 或确认框提示。

## 目录结构

| 路径 | 说明 |
|---|---|
| `shell\YingLongToolbox\` | WinUI 3 外壳、页面、主题、托盘交互和命令面板 |
| `service\YingLongService\` | 后台服务、托盘、开机启动和本地通信 |
| `rust\apps\yinglong\` | Rust 内核源码，构建产物为 `YingLong.Core.dll` |
| `contracts\yinglong.contract.json` | 内核导出、参数和 JSON 字段契约 |
| `installer\yinglong.iss` | Inno Setup 安装器脚本与中英文文案 |
| `tools\` | 契约核对、本地打包和可选签名脚本 |

## 从源码构建

### 环境要求

- Windows 10 19041+ 或 Windows 11 x64；
- .NET 11 SDK 及对应 Windows SDK 目标；
- Rust stable MSVC 工具链；
- PowerShell 7（推荐）；
- 生成安装器时需要 Inno Setup 6。

### 1. 构建 Rust 内核

```powershell
cargo build --release --manifest-path rust\Cargo.toml
Copy-Item rust\target\release\yinglong_core.dll rust\dist\YingLong.Core.dll -Force
```

### 2. 构建外壳和服务

如果使用自行编译且未签名的内核，需要显式打开开发构建放行开关：

```powershell
dotnet build shell\YingLongToolbox\YingLongToolbox.csproj -c Release -p:Platform=x64 -p:YingLongAllowUnsignedKernel=true
dotnet build service\YingLongService\YingLongService.csproj -c Release -p:Platform=x64 -p:YingLongAllowUnsignedKernel=true
```

官方签名构建不传该开关，并在构建后签名内核、外壳和服务。

### 3. 本地打包

确认 `rust\dist\YingLong.Core.dll` 已存在后，可运行：

```powershell
# 源码/开发包：自动传入未签名内核放行开关，不用于官方 Release
./tools/release.ps1 -Version 1.1.0

# 官方签名包：使用本机 tools/signing 中的证书，并执行内核加载自检
./tools/release.ps1 -Version 1.1.0 -Sign

# 未安装 Inno Setup 时，只生成绿色免安装版
./tools/release.ps1 -Version 1.1.0 -SkipInstaller

# 指定其他内核 DLL 或备份目录
./tools/release.ps1 -KernelDllPath C:\path\YingLong.Core.dll -BackupDirectory C:\output
```

`-Sign` 模式会签名内核、外壳、服务、安装器和卸载器，并运行 `YingLongToolbox.exe --verify-kernel-signature` 发布门禁。签名证书、密码、`signtool.exe` 和期望的证书主题/指纹通过环境变量或本机 `tools\signing\` 目录提供；开源仓库不包含私钥和密码。

官方包使用项目自签名证书和固定指纹钉扎。由于它不是公共 CA 签发的代码签名证书，Windows SmartScreen 仍可能显示“未知发布者”，但程序内部的内核签名校验会按指纹和主题接受该证书。

## 文档

- [使用说明](docs/使用说明.md)
- [更新日志](CHANGELOG.md)
- [贡献指南](CONTRIBUTING.md)
- [开源说明、品牌与免责声明](开源说明.md)

## 许可证与品牌

- 源代码采用 [MIT License](LICENSE)。
- “应龙”“YingLong”名称、Logo、应用图标、安装器视觉和相关品牌素材不随 MIT 许可证转让商标或品牌权益；修改版公开分发前建议替换名称和视觉素材。详见 [开源说明](开源说明.md#品牌素材政策)。
- 第三方组件和资源遵循各自许可证。

## 免责声明

本软件会调用系统设置、网络、启动项、服务、注册表、更新和恢复相关接口。请在理解操作影响的前提下使用，并提前备份重要数据。作者和贡献者不对数据丢失、系统故障或间接损失承担责任。

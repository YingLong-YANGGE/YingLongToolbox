# 贡献指南

感谢你关注应龙工具箱开源线。提交 Issue、修改代码或文档前，请先阅读本说明。

## 开发原则

### 1. 内核先行

新增系统能力时，优先修改 `rust\apps\yinglong`：

- 能力实现、失败路径和可展示的错误文案优先放在 Rust 内核；
- 保持导出函数、参数、返回码和 JSON 字段稳定；
- 再按契约增加或更新 `YL_*` 导出；
- 外壳和服务主要负责界面、状态展示和本地调用，不把核心系统操作逻辑散落到 UI 事件中。

### 2. 保持契约一致

修改内核导出、外壳 P/Invoke 或 JSON 数据结构时，需要同步更新：

```text
contracts\yinglong.contract.json
rust\apps\yinglong\
shell\YingLongToolbox\
```

提交前建议运行契约核对脚本：

```powershell
pwsh -NoProfile -File .\tools\check-contract.ps1 -Dll .\rust\dist\YingLong.Core.dll
```

## 构建与测试

Rust 内核：

```powershell
cargo test --manifest-path rust\Cargo.toml
cargo build --release --manifest-path rust\Cargo.toml
```

外壳和服务：

```powershell
# 使用自行编译的未签名内核时，需要打开开发构建放行开关
dotnet build shell\YingLongToolbox\YingLongToolbox.csproj -c Release -p:Platform=x64 -p:YingLongAllowUnsignedKernel=true
dotnet build service\YingLongService\YingLongService.csproj -c Release -p:Platform=x64 -p:YingLongAllowUnsignedKernel=true
```

官方签名发布使用 `tools\release.ps1 -Sign`；不要在公开 Issue 或 PR 中提交 PFX、密码或本机私钥。

当前工程仍包含历史警告。提交时应确保新增代码不引入编译错误，并尽量避免新增明显的警告。

## 代码风格

- C# 工程沿用现有 SDK 风格和语言版本；当前工程未启用隐式 `using` 和可空引用类型强制检查，修改时请与所在项目保持一致。
- UI 文案使用简体中文，术语和按钮风格尽量与现有页面一致。
- 不提交本机绝对路径、个人配置、访问令牌、证书密码或真实用户数据。
- 不提交 `bin`、`obj`、`target`、`_build`、`dist` 等构建产物。

## 提交 Pull Request

建议一个 PR 只解决一类问题，并在描述中说明：

1. 修改目的和影响范围；
2. 是否改变 `YL_*` 契约、配置结构或安装 / 卸载行为；
3. 已执行的构建、测试或手动验证；
4. 截图或录屏（涉及界面变化时）。

涉及系统操作、安装器、卸载逻辑、开机启动或签名流程的修改，需要特别说明回滚方式和对已有安装的影响。

## 品牌素材

代码采用 MIT 许可证，但“应龙”“YingLong”名称、Logo、图标和安装器视觉素材不随代码许可证自动转让。修改版公开分发前，请替换为自己的名称和品牌素材，避免让使用者误认为衍生版本来自原作者。

## 安全问题

不要在公开 Issue 中贴出证书私钥、密码、完整日志、主机名、用户名、IP 或其他个人信息。若发现可被恶意利用的安全问题，请通过仓库维护者提供的私密渠道报告；仓库尚未配置安全联系方式时，应避免公开利用细节。

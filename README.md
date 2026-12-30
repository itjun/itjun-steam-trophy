# itjun-steam-trophy

[Steam 成就管理器](https://itjun.github.io/itjun-steam-trophy/)  /  [本地构建](#building)

在 Windows 上搜索 Steam 游戏，查看成就进度和解锁条件，管理成就和统计数据。客户端使用 WinUI 3，支持浅色、深色和跟随系统。

使用前请启动 Steam 并登录。统计数据默认只读，启用编辑后才能修改。保存前请核对改动，重置成就后无法恢复原来的解锁时间。

本项目由 itjun 独立维护，基于 Rick（gibbed）的 [Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager) 修改。保留原项目的 [zlib 许可证](LICENSE.txt)。客户端已改为 x64 架构，使用独立进程读写游戏统计。

## Building

仅支持 x64 版 Windows 10（2004 / Build 19041 起）和 Windows 11 桌面系统。主程序和统计子进程均加载 Steam 的 `steamclient64.dll`，不支持 x86、ARM64 和 Windows Server。

四个项目统一使用 .NET 10 LTS 和 C# 14。界面使用 WinUI 3 和 Windows App SDK 2.7.2 稳定版。编译目标为 Windows SDK 10.0.26100.0，最低运行版本仍为 10.0.19041.0。

构建需要 .NET 10 SDK（10.0.405 或同系列更新补丁）和 NuGet 访问权限。便携版自带 .NET 和 Windows App Runtime。

```
dotnet build SAM.sln -c Debug -p:Platform=x64
```

Output: `SAM.WinUI\bin\x64\Debug\net10.0-windows10.0.26100.0\win-x64\SAM.WinUI.exe` (self-contained Windows App Runtime; `SAM.Worker.exe` is deployed alongside).

## Solution layout

| Project | Purpose |
| --- | --- |
| `SAM.API` | Steam `steamclient64.dll` ThisCall/v-table interop (from the original codebase) |
| `SAM.Core` | UI-agnostic business logic: game list, stats worker protocol, family-sharing probes, installed-game scan |
| `SAM.Worker` | Hidden subprocess host (`--stats-worker=<appId>`, `--probe-appctx=<appId>`) — Steam's `ISteamUserStats` binds to the process-level AppId context |
| `SAM.WinUI` | WinUI 3 desktop client (Fluent 2) |

Debug arguments: `--theme=dark|light|system`, `--open-game=<appId>`.

[迁移记录](docs/MIGRATION.md)保留了旧版框架和构建命令。当前构建以本页和 `Directory.Build.props` 为准。

## Releases & auto-update (portable)

Releases are published to GitHub Releases via [Velopack](https://velopack.io) (`.github/workflows/release.yml`) as a **portable zip** — no installer. Download the zip, extract it to any writable folder, and run `Steam Achievement Manager.exe`. The app checks for updates on startup (toggle in 设置) and can also check manually; updates download with a progress dialog and apply **in place**, then the app restarts into the new version. Nothing is written outside the extracted folder (settings and caches still live in `%LOCALAPPDATA%\SAM`).

- **Release a version**: `python scripts/release.py release X.Y.Z` — bumps the version (and optionally `--force` to make it a required update, `--prerelease` to rehearse without clients seeing it), commits, tags, and pushes to trigger CI. Add `--dry-run` to preview. The manual equivalent: bump `<Version>` in `SAM.WinUI/SAM.WinUI.csproj`, optionally set `minimumRequired` in `update-policy.json`, then `git tag vX.Y.Z && git push origin vX.Y.Z`.
- **Pack locally** (no GitHub needed): `dotnet tool install -g vpk --version 1.2.161`, then `python scripts/release.py pack` — runs `dotnet publish` + `vpk pack` into `Releases/` and generates `update-manifest.json` for offline update testing.
- **Forced vs optional updates**: a release is optional by default. If `minimumRequired` in `update-policy.json` (synced automatically with `release --force`) is above the user's version, the client shows a non-dismissable update dialog — they must update or exit.
- **Rehearse a release**: run the workflow manually with *prerelease* checked — prereleases are invisible to clients and can be deleted and re-published.
- No code-signing certificate is configured, so the first run of a freshly downloaded exe may trigger SmartScreen ("More info → Run anyway"). Updates afterwards are incremental (a few MB) and applied in place.
- For self-update to work, the portable folder must be writable (don't extract into `Program Files`).

Update source override for testing: set `SAM_UPDATE_SOURCE` to a local `vpk pack` output directory and the app checks that directory instead of GitHub.

## Attribution

Most (if not all) icons are from the [Fugue Icons](https://p.yusukekamiyamane.com/) set.

# prttt's Rebalance — Energy & Deck Cycling

首个测试版本为 v0.1.0。展示名称已更新，内部 ID 保持 `Rebalance_by_sts1_revival`。

2026-12-23：v0.1.6 已通过官方上传器更新同一条目（3819462077），中英文简介均已读回验证，BaseLib 依赖保持不变。卡图适配先古卡卡框：全神贯注、死亡收割、自举循环、核心电泳改用先古全卡面卡图（250×350 / 606×852）；补上增生能力图标；玩法无改动。Release 构建通过，尚未实机复测。

2026-12-23：v0.1.5 已通过官方上传器更新同一条目（3819462077），中英文简介均已读回验证，BaseLib 依赖保持不变。主要是增加卡图：新增与回归卡牌补上卡图（暗影聚集、追打直接引用原版卡图），并补上天人形态、操控现实、自我修复、以拳对话的能力图标；玩法无改动。Release 构建通过，CompatCheck 对 v0.111.1 无问题，尚未实机复测。

2026-12-23：v0.1.4 已通过官方上传器更新同一条目（3819462077），中英文简介均已读回验证，BaseLib 依赖保持不变。适配游戏 v0.111：随版本变化的 API 统一走 `Compat/GameCompat.cs`，补丁按类挂载，一份 DLL 兼容主分支与测试分支；移除灼热攻击，踩踏回到战士卡池；新增猎人先古牌全神贯注（古老牙齿：生存者 → 全神贯注，取代中和 → 压制）。Release 构建通过，CompatCheck 对 v0.111.1 无问题，尚未实机复测。

2026-10-23：v0.1.3 已通过官方上传器更新同一条目（3819462077），中英文简介均已读回验证，BaseLib 依赖保持不变。修复改动卡与新增卡的伤害、格挡显示：本地化变量补上 `:diff()`（SimpleLoc 写 `!D!`/`!B!`/`!CD!`），卡面数值随力量、敏捷、易伤等加成变化；实际结算不变。Release 构建通过，尚未实机复测。

2026-10-20：v0.1.2 已通过官方上传器更新同一条目（3819462077），中英文简介均已读回验证，BaseLib 依赖保持不变。吞噬生命基础每打出一张灵魂召唤2，升级改为固有；牺牲成功杀死奥斯提后额外获得2点能量，其余效果不变。Release 构建通过，尚未实机复测。

2026-10-19：v0.1.1 已通过官方上传器更新同一条目（3819462077），中英文简介均已读回验证。杂技恢复罕见；弹跳药瓶恢复原版效果并降为普通；删除狂野打击；飞剑回旋镖恢复原版普通卡及效果；欺凌恢复原版卡池。Release 构建通过，尚未实机复测。

在仓库根目录执行：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File ./workshop/Prepare-Release.ps1
```

脚本使用已还原的 NuGet 包，生成 Release DLL、PCK 和 manifest，并填入英文默认工坊简介。输出在 `publish/prttts-rebalance/`，不会复制到游戏安装目录。如果本机尚未还原依赖，先执行 `dotnet restore ./Rebalance_by_sts1_revival.csproj`。

发布前用本次 Release 包在游戏中确认加载、五个角色卡池和中英文本；编译成功不能代替实机验证。manifest 的最低游戏版本是 0.107.0，BaseLib 最低版本是 3.3.6，尚未重新验证所有后续游戏版本。

检查 `workshop.json` 和 `image.png`。当前可见性设为 public，上传后会公开。封面是简洁文字封面，可替换。

使用官方 ModUploader，在其所在目录执行（把路径替换为实际发布目录）：

```powershell
.\ModUploader.exe upload -w "C:\path\to\prttts-rebalance\publish\prttts-rebalance"
```

Steam 需要运行并登录对应账号。保留上传器生成的 `mod_id.txt`；以后重新打包到同一目录并上传，即更新同一工坊条目。打包脚本不会删除该文件。

官方工具及格式说明：https://github.com/megacrit/sts2-mod-uploader

v0.1.0 已于 2026-10-13 通过官方上传器上传：[创意工坊条目](https://steamcommunity.com/sharedfiles/filedetails/?id=3819462077)。上传器返回成功并添加 BaseLib 依赖；本次未完成发布包实机复测。`description.english.txt` 和 `description.schinese.txt` 分别是英文和简体中文简介来源。官方上传器不提供语言字段；上传文件后需运行下述工具更新两种语言。

工坊条目 ID 为 `3819462077`。新克隆仓库首次准备更新时，把该数字写入生成的官方工作区 `mod_id.txt`，再运行上传器，以更新已有条目。

## 分语言更新简介

官方工具上传内容后，在整体仓库根目录执行：

```powershell
dotnet build ./workshop/LocalizedMetadata/LocalizedMetadata.csproj
dotnet ./workshop/LocalizedMetadata/bin/Debug/net10.0/LocalizedMetadata.dll ./workshop
```

独立公开仓库中移除命令里的 `sts2/` 前缀。此辅助工具需要 .NET 10 SDK、运行中的 Steam 和本机游戏的 Steamworks.NET 程序集；非默认游戏路径通过构建参数 `-p:SteamDataDir="游戏数据目录"` 指定。

工具固定更新条目 `3819462077`，先核对游戏与所有者，再分别设置 `english` 和 `schinese` 的标题及描述，并读取验证。它不上传游戏文件，不改变依赖、可见性或分支范围。两份简介使用 Steam BBCode 链接。2026-10-13 两种语言均上传并读回验证成功。

使用游戏内上传 Mod 时，将两份简介分别填入其对应语言记录；不要再把中英文本合并成一个描述。

## 备用：游戏内 Workshop Uploader

主流程继续使用官方上传器；两种方式都上传本机编译的文件。游戏内上传 Mod 提供发布界面，不负责替本项目编译。

打包脚本同时生成 `publish/in-game-uploader/Rebalance_by_sts1_revival/`，其中只有同一份 Release DLL、PCK 和 manifest。关闭游戏后，把这个文件夹复制到游戏安装目录的 `mods/` 下；已有同名文件夹时只覆盖这三个文件，保留上传记录。然后启动游戏，确认本地 Mod 加载正常。

订阅并启用 [Workshop Uploader](https://steamcommunity.com/sharedfiles/filedetails/?id=3748678645) 及其依赖 RitsuLib，在游戏主菜单的 Mod 设置附近打开上传界面，选择本地 `prttt's Rebalance`。RitsuLib 是上传工具的依赖，本 Mod 的玩家依赖仍然只有 BaseLib。

填写或选择以下材料：

| 字段 | 内容或来源 |
| --- | --- |
| 标题 | `prttt's Rebalance` |
| 简介 | `workshop/description.english.txt` 与 `description.schinese.txt`，分别填写对应语言简介 |
| 主预览图 | `workshop/image.png` |
| 必需工坊项目 | BaseLib，工坊 ID `3737335127` |
| 可见性 | public（公开） |
| 更新说明 | `v0.1.0 — Initial testing release. Energy & Deck Cycling.` |
| 上传内容 | 选择内容与元数据一起上传；确认包含 DLL、PCK、JSON |

官方 `workshop.json` 不假定能被此 Mod 直接导入，以上字段按界面填写。其游戏版本范围指 Steam 分支范围，与 manifest 的 `min_game_version` 数字不同；按实际测试分支选择，不要把 `0.107.0` 填作分支名。

如果已经通过官方工具发布，先把同一本地 Mod **绑定到已有工坊条目**：条目 ID 从官方发布目录的 `mod_id.txt` 或工坊链接取得，再上传更新，避免另建重复条目。如果先使用游戏内工具发布，切回官方工具前，把同一条目 ID 写入官方发布目录的 `mod_id.txt`。

游戏内工具会在本地 Mod 文件夹的 `.sts2-workshop-uploader/` 保存上传记录，默认不上传这些记录。本仓库已忽略该目录；保留本机记录便于后续更新。两个工具的记录独立维护，切换工具后要核对标题、简介、依赖和图片。

工具行为来源：[作者 README](https://github.com/BAKAOLC/STS2-WorkshopUploaderMod)。目前只准备备用目录和说明，未安装上传 Mod、复制到游戏目录或上传。

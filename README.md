# 祀 · SiChar（杀戮尖塔 2 角色 Mod）

《明日方舟：终末地》联动角色 mod：1 个角色、84 张卡牌、6 件遗物、5 瓶药水、独立能量表盘、BGM / 3D 战斗立绘 / 四语种战斗语音。

创意工坊条目：[3833583546](https://steamcommunity.com/sharedfiles/filedetails/?id=3833583546)

## 依赖

- 游戏 **Slay the Spire 2 v0.113.1+**
- [BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127) **v3.4.8+**（必需）

## 目录

| 路径 | 说明 |
|---|---|
| `mods_src/ModSiChar/` | C# 工程（`dotnet build` → `SiChar.dll`） |
| `mods_src/GodotSiChar/` | Godot 资源工程（`--export-pack` → `SiChar.pck`） |
| `docs/` | 设计文档、平衡分析、协作约定 |
| `CHANGELOG.md` | 按日期归档的所有改动（含数值、md5） |

> 仓库**不包含**大体积二进制：`dist/*.pck`、`assets3d/`（3D 模型与语音，约 53 MB）、美术源文件。发布包请从创意工坊获取，或在本地用下面步骤自行构建。

## 构建

```bash
# 1) C# 程序集
cd mods_src/ModSiChar
dotnet build SiChar.csproj -c Release

# 2) 资源包（需要 Godot 4.5.1 mono）
cd ../GodotSiChar
Godot_v4.5.1-stable_mono_win64_console.exe --headless --path . --export-pack pck ../../dist/SiChar.pck
```

把 `SiChar.dll`、`SiChar.pck`、`SiChar.json`（可选 `assets3d/`、`config.json`）放进游戏目录：

`<游戏目录>/mods/SiChar/`

## 开发说明

- 角色模型与卡池走 BaseLib 的 `CustomCharacterModel` / `CustomCardPoolModel`；
- Harmony 补丁按类逐个安装（`ModInitializer` 里反射遍历），单条失配不会连坐其它补丁；
- 三套体系：**息壤**（燃料→能量）、**墨痕/墨水**（标记→爆发）、**化物/写意**（层数→融合）。

## 许可

MIT，见 [LICENSE](LICENSE)。游戏本体与《终末地》相关素材版权归其各自权利人所有。

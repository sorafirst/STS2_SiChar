# 杀戮尖塔 2 Mod 工作区

## 目录
- mods_src/ModSiChar/    —— 祀 的 C# 工程（dotnet build 出 SiChar.dll）
- mods_src/GodotSiChar/  —— 祀 的 Godot 资源工程（--export-pack 出 dist/SiChar.pck）
- dist/                  —— 发布包（当前 SiChar.pck）
- docs/                  —— 计划书、教学文档、祀-自测清单.md
- 素材库/                —— mod 素材（祀 的原始图、成品卡图）
- tools/                 —— 截图/点击/切图/生成器脚本
- .tools/                —— Godot 4.5.1 mono、GDRE、dotnet-sdk 压缩包
- webui/                 —— 卡面生成器（index.html + data/effects.json）
- game_decomp/           —— 游戏本体反编译源码（查 API 用，别删）
- _archive/              —— 早期工程归档（NonoChar / NonoDoomCard / 旧卡 mod / 皮肤 demo）
- screenshots/           —— 过程截图

## 出包三步（bash）
```
cd mods_src/ModSiChar && C:/Users/hkc/.dotnet/dotnet.exe build SiChar.csproj -c Debug
cd mods_src/GodotSiChar && ../../.tools/Godot_v4.5.1-stable_mono_win64/Godot_v4.5.1-stable_mono_win64_console.exe --headless --path . --import
cd mods_src/GodotSiChar && ../../.tools/Godot_v4.5.1-stable_mono_win64/Godot_v4.5.1-stable_mono_win64_console.exe --headless --path . --export-pack pck E:/ai/杀戮尖塔2mod/dist/SiChar.pck
cp dist/SiChar.pck D:/steam/steamapps/common/Slay the Spire 2/mods/SiChar/SiChar.pck
cp mods_src/ModSiChar/bin/Debug/SiChar.dll D:/steam/steamapps/common/Slay the Spire 2/mods/SiChar/SiChar.dll
```
# 角色 Mod 准备清单（以「祀 / Si - 明日方舟：终末地」为例）

依据本仓库已跑通的例子：ModChar（C# 侧）+ GodotChar（资源侧）+ mods/NonoChar（三件套）。
标签含义：**【你出】** = 只有你能提供的素材/决策；**【我写】** = 我直接产出的代码与资源。

---

## 0. 先定 8 个决策（不定完，后面会返工）

| # | 决策 | 说明 | 影响 |
| --- | --- | --- | --- |
| 1 | Mod id | 例如 SiChar。**id = mods 下文件夹名 = json/dll/pck 文件名**，且会成为所有模型 id 的前缀（SICHAR-SI_CHARACTER） | 全项目 |
| 2 | 角色 id | 类名 SiCharacter -> Entry SI_CHARACTER | 本地化键 |
| 3 | 初始生命 / 初始金币 | 原版区间 70~80 HP、99 金币 | 平衡 |
| 4 | 色系（框架色/能量色） | 决定卡框 card_frame_*_mat 与能量图标；没把握就复用原版色（如 necrobinder） | 卡面观感 |
| 5 | 机制关键词 | 一句话说清「这个角色的玩法身份」（例：余烬＝起手给力量） | 卡池设计 |
| 6 | 卡池规模（首版） | 建议 **12~16 张**：初始 2 张 + 每稀有度 >=2 | 可玩性 |
| 7 | 立绘方案 | A. 复用原版骨骼占位（PlaceholderID，几分钟可用）B. 自制 Spine 骨骼（数天） | 工作量最大项 |
| 8 | 语言 | 中文必做，英文建议同时做 | 本地化 |

---

## 1. 素材清单（你出）

### 1.1 必备（缺了进不了游戏或显示 NOPE/?）
- [ ] **角色选择图标** 512x512 PNG（透明底）-> NonoChar/art/<char>_icon.png
- [ ] **角色选择背景大图** 1920x1080 PNG（可选但强烈建议，否则背景是占位色块）
- [ ] **卡面立绘** 每张卡 1 张：AI 出 1344x1024，最终裁 250x190（25:19）
      模板：docs/卡面立绘-构图模板-1344x1024.png，裁切脚本 tools/portrait_template.py
- [ ] **起始遗物图标** 81x69 PNG + 同名 outline 版（白色描边）
- [ ] **药水图标**（若做药水池）64x64 PNG

### 1.2 强烈建议
- [ ] **战斗内小人动画**：Spine 三件套 <name>.skel / <name>.atlas / <name>.png（idle / attack / hurt / cast / die）
- [ ] **专属 BGM** 1 首（ogg，可循环）
- [ ] **角色台词**：选中语音、低血量语音、死亡语音（可选）

### 1.3 文案（你出文字，我来排版）
- [ ] 角色名「祀」+ 称号（例：残响行者）
- [ ] 角色描述 1~3 句（角色选择界面显示）
- [ ] 人称：他/她/它 + 对应的 4 个代词键
- [ ] 解锁条件文案（没有就写「初始可用」）
- [ ] 每张卡：名字 + 效果 + 费用 + 类型 + 稀有度（**用中文写效果即可，我转成官方措辞与代码**）

---

## 2. 代码清单（我写，你只需审效果）

### 2.1 工程骨架
- [ ] ModChar/SiChar.csproj —— net9.0，引用 sts2.dll / GodotSharp.dll / 0Harmony.dll / BaseLib.dll，全部 Private=false
- [ ] ModChar/ModInitializer.cs —— [ModInitializer(nameof(Initialize))]，static 无参；里面注册配置、注册池
- [ ] ModChar/Diagnostics.cs —— 临时探针（id / 立绘 / 卡池稀有度覆盖），交付前可保留

### 2.2 角色本体
- [ ] ModChar/Characters/SiCharacter.cs —— CustomCharacterModel：
      StartingHp、StartingGold、StartingDeck、StartingRelics、
      CardPool / RelicPool / PotionPool、PlaceholderID（没有骨骼就填原版角色）、
      CustomCharacterSelectIconPath、性别/代词、卡框颜色参数
- [ ] ModChar/Pools/SiCardPool.cs —— Title、EnergyColorName、CardFrameMaterialPath、H/S/V、IsShared、DeckEntryCardColor、GenerateAllCards()
- [ ] ModChar/Pools/SiRelicPool.cs —— GenerateAllRelics()（**起始遗物必须在这里**，否则选人即崩）
- [ ] ModChar/Pools/SiPotionPool.cs —— 同上（可先返回空）

### 2.3 卡与遗物
- [ ] ModChar/Cards/SiStrike.cs / SiDefend.cs —— 初始打击/防御
- [ ] ModChar/Cards/*.cs —— 其余卡，**每个稀有度至少 2 张**
- [ ] ModChar/Relics/SiStarter.cs —— 起始遗物（RelicRarity.Starter）
- [ ] 可选：ModChar/SiConfig.cs —— 游戏内配置页（开关 + 数值滑条）

### 2.4 关键代码契约（返工点都在这里）
- 卡：base(费用, CardType.X, CardRarity.Y, TargetType.Z, true, false) + CanonicalVars + OnPlay + OnUpgrade
- 状态类数值必须走索引器：DynamicVars["StrengthPower"].BaseValue
- 群体卡：TargetingAllOpponents(CombatState) + PowerCmd.Apply<T>(choiceContext, CombatState?.HittableEnemies, ...)
- 目标类型要写全名：TargetType.AnyEnemy（不能省成 AnyEnemy）

---

## 3. 资源清单（我写，资源你放进对应目录）

```
GodotChar/
  project.godot                     # features: 4.5 + C#
  export_presets.cfg                # export_filter = all_resources
  SiChar/
    art/<char>_icon.png             # 【你出】角色选择图标
    art/<card>.png                  # 【你出】每张卡立绘 250x190
    art/<relic>.png / _outline.png  # 【你出】遗物图标 81x69
    localization/zhs/{characters,cards,relics,settings_ui}.json   # 【我写】
    localization/eng/{...}.json                                    # 【我写】
  images/atlases/relic_atlas.sprites/<modid>-<relic>.tres          # 【我写】
  images/atlases/relic_outline_atlas.sprites/<modid>-<relic>.tres  # 【我写】
  images/packed/card_portraits/<pool>/<card>.png                   # 立绘兜底路径（可选）
```

**本地化键必须带 mod id 前缀**（血泪教训）：

```
SICHAR-SI_CHARACTER.title                  = 祀
SICHAR-SI_CHARACTER.titleObject            = 残响行者
SICHAR-SI_CHARACTER.description            = ……
SICHAR-SI_CHARACTER.pronounSubject / pronounObject / pronounPossessive / possessiveAdjective
SICHAR-SI_CHARACTER.unlockText / cardsModifierTitle / cardsModifierDescription
SICHAR-SI_CHARACTER.aromaPrinciple / goldMonologue / bestiaryQuote / eventDeathPrevention

SICHAR-SI_STRIKE.title                     = 打击
SICHAR-SI_STRIKE.description               = 造成{Damage:diff()}点伤害。
SICHAR-SI_STRIKE.selectionScreenPrompt     = 造成{Damage:diff()}点伤害。
```

没有前缀 = 显示原始 key 或「?」，不报错，极难查。

---

## 4. 打包与安装（我执行）

- [ ] dotnet build -c Debug -> SiChar.dll（0 警告 0 错误才算过）
- [ ] Godot headless：--import 然后 --export-pack "pck" <out>.pck
- [ ] pck 内容校验（载入包逐个 load()，确认图片 / atlas / json 都在）
- [ ] 三件套落盘：mods/SiChar/{SiChar.json, SiChar.dll, SiChar.pck}
- [ ] 清单 SiChar.json：

```json
{
  "id": "SiChar",
  "name": "祀 - 自定义角色",
  "author": "Nono",
  "description": "……",
  "version": "v0.0.1",
  "min_game_version": "v0.111.0",
  "has_pck": true,
  "has_dll": true,
  "affects_gameplay": true,
  "dependencies": [ { "id": "BaseLib", "min_version": "v3.4.7" } ]
}
```

- [ ] 启动：cmd /c start "" "steam://rungameid/2868840"（直接跑 exe 会因 Steamworks 初始化失败退出）
- [ ] 日志核验：C:\Users\hkc\AppData\Roaming\SlayTheSpire2\logs\godot.log

---

## 5. 验收清单（逐条打勾，缺一条都不算完成）

| # | 检查项 | 判定方式 |
| --- | --- | --- |
| 1 | 角色出现在选择界面，名字是中文 | 截图 |
| 2 | 生命值/金币/描述/起始遗物正确 | 截图 |
| 3 | 起始牌组 5~10 张，每张中文名与描述正确 | 进游戏看手牌 |
| 4 | 起始遗物图标不是 NOPE | 截图左上角 |
| 5 | 能量宝珠图标正常（不是紫方块） | 截图 |
| 6 | 打完一场 -> **奖励界面正常弹出** | 截图（最容易漏的一条） |
| 7 | 奖励里出现的卡中文名/描述正常 | 截图 |
| 8 | 图鉴里角色卡可见，? 未发现态可点亮 | 百科大全 |
| 9 | 日志 0 Exception | grep -c Exception godot.log |
| 10 | 配置页（若做了）能改数值且生效 | 模组配置 -> 重启 |

---

## 6. 已知坑（我已踩过，你不用再踩）

| 坑 | 现象 | 原因/修法 |
| --- | --- | --- |
| mod 模型 id 带前缀 | 角色名显示 NONOCHAR-NONO_CHARACTER、描述是「?」 | 本地化键必须写 <MODID大写>-<ENTRY> |
| 卡池只有 Basic | 战斗胜利后**卡住**，奖励永不弹 | 每个稀有度都要有候选卡（日志搜 couldn't generate a valid rarity） |
| 起始遗物不在遗物池 | 点确认选人瞬间崩溃 | 池的 GenerateAllRelics() 必须返回它（Sequence contains no matching element） |
| 能量色不存在 | 日志 Missing sprite 'card/energy_xxx' | EnergyColorName 用原版已有色，或自己提供图标 |
| 遗物图标缺失 | 顶栏红色 NOPE | 补 relic_atlas.sprites/<entry>.tres + 81x69 PNG |
| 立绘比例错 | 卡面被拉伸/裁掉脸 | 250x190（25:19），AI 出图用 1344x1024 |
| 中文措辞不一致 | 和原版卡对比很怪 | 抄原版句式：造成{X:diff()}点伤害。 / 获得{N:diff()}点[gold]格挡[/gold]。，数值与文字之间**不加空格** |
| 改档风险 | 局内有本 mod 卡时关 mod -> 读档报错 | 加卡 mod 通用问题，换卡前先放弃该局 |
| 描述里的换行 | 显示成字面换行符 | JSON 里必须是真转义换行，生成器拼接时不要二次转义 |

---

## 7. 建议推进顺序（每步都可独立验收）

1. **M0 骨架跑通**：1 个角色 + 打击/防御 + 1 遗物 + 4 张不同稀有度卡 -> 能选人、能打一局、奖励能弹。
2. **M1 素材替换**：图标、卡面立绘、遗物图标换成「祀」的。
3. **M2 卡池成型**：12~16 张卡，逐张过编译器 + 数值体检。
4. **M3 表现力**：Spine 小人动画、BGM、台词。
5. **M4 打磨**：配置页（开关/数值）、遗物扩展、事件与药水。

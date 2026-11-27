# 祀 · SiChar 更新日志

按日期倒序排列，同一天内分「修正 / 数值 / 文案 / 新增 / 工程」五类。
每次改动（bug 修复、卡牌数值增减、机制调整、文案与立绘替换）都会在当天小节里追加一行，不再改动历史条目。

---

## 2026-11-25 化物改版（v1.5.0，进行中）

### 新增
- **写意**：新 Power `SiWriteIntentPower`（Counter 层数，图标用作者给的墨龙头像 → `si_write_intent_icon.png` 64 / `si_write_intent_big.png` 256，白底已抠）。语义按作者选定的 **B**：`写意 N` = 无条件 +N 层（`SiWriteIntent.Add`）。
- 化物改版第一步：4 张化物**能力牌**全部改成**衍生牌**（1 费 / 保留 / `MaxUpgradeLevel = 0`，沿用原卡面与本地化 key）：行度=抽 3、存禄=10 格挡、解燥=消耗最多 3 张手牌、用奇=10 伤害。

### 数值
- **墨涌**：`对所有敌人造成 8 点伤害` + `写意 5`（原：6 伤 + 每个化物 +3）。
- **墨阵**：`获得 8 点格挡` + `写意 4`（原：6 格挡 + 每个化物 +3）。

### 工程
- 版本 **v1.5.0**：dll `FF058111C133978B0779B3F125199070`、pck `D01C14C754E0525FE69D42ED73F04F4D`，已装机；未上传工坊。
- **占位**：`SiBehemothMight`（巨兽之力）暂时只按旧的 4 个 MinionPower 结算，代码里标了 `TODO(化物改版占位)`。
- **重绘**（0 费 / 普通 / 技能）：选择抽牌堆中的 1 张化物牌，将其变化为任意一种化物牌（`CardSelectCmd.FromCombatPile` + `FromChooseACardScreen` + `CardCmd.TransformTo<T>`）；抽牌堆没有化物牌时不可打出。卡面用作者给的第二张图裁成 250×190（`sichar-si_redraw.png`），已进卡池 Common。
- **写意首次召唤**：每场战斗第一次获得写意（Power 不存在 → 施加）时，先弹 4 选 1 选一张化物牌加入手牌，再叠层数（`SiWriteIntentPower.SummonFirstCrea`）。
- 文案：化物关键词说明改成新体系（「化物是手里的衍生牌 + 写意层数 + 首次选一张入手」），新增写意 Power 的中英说明。
- **5 张不能转的牌统一改成「写意 10」**（作者要求，属占位）：巨兽之力（稀有·能力）、点睛之笔（罕见·技能）、献祭（罕见·攻击·全体）、移花接木（罕见·技能）、同气连枝（罕见·能力）。费用/稀有度/类型/卡面都不动，效果只剩 `写意 10`（`SiWriteIntent.Add(..., 10, this)`），中英描述同步为「写意{WriteIntent:diff()}。」。
- 顺带清掉了这几张牌对旧体系的依赖（`SiMinionRegistry`、`SiMinionCard.KeywordTip()`、`SiSymbiosisPower` 等不再被卡牌引用；对应的 Power 类留在代码里但已无人使用）。
- **4 张「读层数」的牌改成读写意**（作者确认的数值）：
  - **机灵的伙计**：造成 `6 + 写意` 伤害、获得 `6 + 写意` 格挡（升级 基础 6 → 8）；
  - **画中争锋**：0 费，消耗 1 张燃料 → 写意 +3（升级 +4）；
  - **泼墨成雨**：2 费 / 稀有 / 消耗 → 写意 +3（升级 +5）；
  - **修补**：烧掉三堆里的全部墨壤，**每张 +3 写意**（升级 +4）。
  中英描述同步（机灵的伙计改用 `{CalculatedDamage}/{CalculatedBlock}` 显示真实数值）。
- 版本 **v1.5.0**（第三提交）：dll `027FF38FBE215FD2ECD0E40E09C0A1B1`、pck `C572333A5DFC797130E59779835D7EC3`。
- **修复：第一次写意没有弹「选择化物」**。根因：`CardSelectCmd.FromChooseACardScreen` 的源码里有硬限制 —— `if (cards.Count > 3) throw new ArgumentException(...)`，而我们传了 4 种化物，异常被 `try/catch` 吞掉，于是「什么都没发生」。改用 `CardSelectCmd.FromSimpleGrid`（支持任意张数，弹网格选择界面），并用自定义提示 `SICHAR-SI_CREA_PICK_PROMPT` = 「选择一张化物牌加入你的手牌。」；`重绘` 的目标选择同样从 `FromChooseACardScreen` 换成 `FromSimpleGrid`（提示 `SICHAR-SI_CREA_TRANSFORM_PROMPT`）。
- **文案**：卡片描述里的「写意」全部加 `[gold]`（墨涌 / 墨阵 / 画中争锋 / 泼墨成雨 / 修补 / 机灵的伙计 / 5 张占位牌），写意 Power 的描述改成铸造同款句式：「每场战斗第一次[gold]写意[/gold]时，任选一张[gold]化物牌[/gold]加入你的[gold]手牌[/gold]。增加[gold]化物牌[/gold]的[gold]写意[/gold]层数。」
- 版本 **v1.5.0**（第四提交）：dll `A04D0C9CF8F2EDA6C6A0A424EB9490CF`、pck `5FA0566D90368F67F74604E376A5CBFB`。
- **化物体系第二批（升级 + 11 张牌改写）**：
  - 墨涌 升级：10 伤 / 写意 6；墨阵 升级：11 格挡 / 写意 5；
  - **重绘**：基础 **1 费**、升级 **0 费**，对象从抽牌堆改成**手牌中的化物牌**；
  - **机灵的伙计** → 罕见/技能/1 费/消耗：将弃牌堆的 1(2) 张牌变化为**随机**化物牌；
  - **献祭** → 1 费/攻击/罕见：消耗手牌 1 张化物牌，全体 12(15) 伤害 + 1(2) 层易伤；
  - **画中争锋** → 1 费/技能：消耗 1 张息壤，写意 7(9)；
  - **移花接木** → 1 费/攻击：8 伤，本回合每对目标造成过 1 次伤害，写意 2（读 `DamageReceivedEntry`，含本次）；
  - **点睛之笔** → 2 费/技能/消耗（升级去消耗）：选**最多** 1(2) 张手牌化物获得重放 1（`CardSelectorPrefs(0..N)`，可以一张不选）；
  - **同气连枝 → 画意**：1 费能力，回合开始写意 4(5)（新 `SiHuayiPower`）；
  - **拓印 → 画来**：1 费技能，把任意牌堆里的所有化物牌放进手牌 + 写意 3(5)；
  - **泼墨成雨**：写意 30、消耗；
  - **修补** → 1 费/稀有/技能：移除所有敌人的墨痕，每层写意 2(3)；
  - **巨兽之力** → 稀有/技能/2(1) 费/消耗：将手牌中所有牌变化为随机化物牌（新增 `SiCreaUtil.TransformToRandomCrea`，随机数走 `Rng.CombatCardGeneration` 保证联机一致）。
- 版本 **v1.5.0**（第五提交）：dll `C10FB37D25322E9E3B3812F6D10E9072`、pck `79661DE615A2B3BE8370A093BAFDCC1F`。
- **移花接木修正**：命中计数改为**结算完再数**（本次这一下也算「对目标造成过 1 次伤害」），所以最低就是写意 2 —— 之前「先数后打」在不含本次时，回合第一击会数到 0 层，看起来像没触发。dll `4E97197D…`。
- **画意 Power**：图标改成卡面缩略图（`si_huayi_icon.png` / `_big.png`，从 `sichar-si_symbiosis.png` 裁方形），补上缺失的本地化 —— `SICHAR-SI_HUAYI_POWER` 标题「画意」、描述「你的回合开始时，增加写意层数。」（此前显示的是原始 key）。
- **移花接木**：打出后会在能力栏挂一个提示位 `SiYihuaPower`（图标取卡面 `sichar-si_transplant.png`），description/smartDescription「本回合你每对目标造成过1次伤害，写意[blue]{Amount}[/blue]层。」，`AfterSideTurnEnd` 自动移除。
- 版本 dll `7BC3F3D8…`、pck `288CD5E1…`。
- **文案精简（作者要求，别再自己加解释）**：
  - 移花接木：删掉「（不含本次）」括号；
  - 运筹：删掉「（最低为0）」；
  - 画意：「你的回合开始时，写意4（5）。」；
  - 点睛之笔：**去掉「消耗」关键词**（连带升级里的去除消耗一起删），现在就是 2 费技能、升级只加可选张数 1→2。
- 版本 dll `DB70043F…`、pck `445444EC…`。
- **画来 卡面文案改成作者原文**：「不论何处，将所有**化物牌**放入**手牌**，**写意**3（5）。」（不再自己改措辞）。pck `0825B4DA…`。
- **泼墨成雨**：升级补上 —— 写意 30 → **40**（`OnUpgrade` +10）。dll `F93424658B2AB0D641D6818D8B3355AD`（pck 未变，本次纯 C#）。
- **三处调整**：画来不再从消耗堆取牌；移花接木改为「不含本次」的命中计数，且升级 **写意 2 → 3**（`IntVar WriteIntent` + `OnUpgrade +1`）；文案同步。版本 dll `9FBC1166…`、pck `3754E96C…`。
- **化物牌关键词上卡面**：4 张化物牌（行度/存禄/解燥/用奇）的 `CanonicalKeywords` 加上 `SiKeywords.Huawu`，关键词标题改为 **化物牌**，会像「保留」一样以黄色关键词显示在描述最上方；关键词说明同步成新体系（衍生牌 + 保留 + 写意层数）。
- 版本 **v1.5.0**（第二提交）：dll `F87BD556650DE5EDEFA17E4A1DE424AD`、pck `7A18AFE45306843B4DD0931C2DDDD534`。
## 2026-11-25

### 美术
- **选人界面背景重做（作者确认 C1 版）**：原图是白底 + 立绘居中（左侧文字面板直接压在立绘上）。新图 2560×1600：白 → 玉绿的竖向渐变（顶 `#FFFFFF` → 底 `#AAD0B8`），立绘改用透明通道版 `素材库/祀/选人界面/背景图-2-白底立绘.webp` 合成，高度 **1840 px**（约放大 1.2×），身体水平位置移到画面 **79.5%**（文字面板右侧），立绘后方加白色柔光把画自带的白色底子化进渐变，右上再加一层淡青玉光晕。
- 文件：`mods_src/GodotSiChar/SiChar/art/si_select_bg.jpg`（644 KB，旧图备份 `si_select_bg.jpg.bak-*`）。重新 `--import`（日志 `reimport | si_select_bg.jpg`）后导出 pck。

### 美术（续）
- **选人界面立绘位置修正（C1 → D64）**：实机看 C1 把人物放得太靠右（身体落在画面 79.5%，右侧被裁）。按实机测量的面板位置（x 12%~47%、y 33%~64%）重新对位：立绘高度仍是 1840 px，**身体移到画面 64%**，立绘左缘正好接在文字面板右侧，右侧裁切也少了。
  文件：`art/si_select_bg.jpg`（767 KB，C1 版留档 `si_select_bg.jpg.bak-*`）；`--import` 重导后导出 pck `4E27A7873384BD646C743FFABB93DD48`。

### 工程
- 版本 **v1.4.7**：pck `4E27A7873384BD646C743FFABB93DD48`，已装机；未上传工坊。
- 版本 **v1.4.6**：pck `7424A3B721CBBB666FC7E1847153383B`（40,152,848 B），dll 未变（沿用 v1.4.4 的 `dd50a9ed…`），已装机；**未上传工坊**。
## 2026-11-24

### 数值
- **引墨**：取消「若本回合消耗过息壤，再抽 1 张牌」；其余不变（1 费 8(9) 伤害、抽 1(2)）。`SiInkTrace` 里删掉了 `WasXirangExhaustedThisTurn` 与条件抽牌，卡面也不再有「条件成立时描金」。
- **向渊行**：伤害 **7(10) → 6(8)**（`DamageVar(7m) → 6m`，升级 +3 → +2）。段数机制不变。
- **展卷**：新增打出限制 —— **本回合未消耗过息壤才能打出**（`IsPlayable => !FuelConsumedThisTurn`，判定读战斗历史 `CardExhaustedEntry` + `SiFuel.IsFuel`）；抽 2(3) 不变。
- **丹青不渝**：去掉「抽 2 张牌」；保留 0 费 → 2(3) 能量 + 2 张息壤。
- **息壤**：去掉「然后弃 1 张牌」；现在是 0 费**抽 2**、保留、消耗。**这是削弱而不是加强**（作者确认）：0 费抽 2 没有弃牌口，手牌很容易顶到 10 张上限「爆手牌」，也没法顺手把诅咒 / 负面状态弃掉 —— 燃料流的过牌容错变差，长手牌时反而卡住。
- **回响**：费用 **2 → 3**，新增 **[虚无]**；升级从「减 1 费」改为「**移除虚无**」（`RemoveKeyword(CardKeyword.Ethereal)`）。

### 数值（第二轮，v1.4.4）
- **回响**：卡面去掉「虚无：回合结束时若仍在手牌中，此牌被消耗。」这句解释，只保留引擎自带的「虚无。」词条与原有能力描述。
- **丹青不渝**：抽牌从 0 张回调为 **1 张**（能量 2(3) + 抽 1 + 2 张息壤）。
- **展卷**：整张重做 —— **0 费，消耗 1 张息壤，抽 3（升级 4）**；取消上一轮的「本回合未消耗过息壤才能打出」限制，改为「手里没有息壤就打不出」（`SiFuel.CanPay`），并补上息壤悬停。
- **一笔勾销**：费用 **2 → 3**（伤害成长机制不变：本场每损失 1 点生命 +1(2) 伤害，升级仍 +1 系数）。

### 工程（v1.4.4）
- dll `BEA2BEA740ADFEC251B9D87D7428C7FA`、pck `70133C971E4217C25C9B9DC640FBCFC6`，已装机；中英描述同步。未上传工坊（条目仍在人工审核队列）。
### 文案
- 上述 6 张卡的中英描述同步：引墨去掉条件句、展卷加限制句、丹青不渝去抽牌行、息壤改为「抽2张牌」、回响补「虚无：回合结束时若仍在手牌中，此牌被消耗。」；顺带补上了 **引墨缺的英文条目**（`SICHAR-SI_INK_TRACE.*` 之前 eng 表里没有，是本地化缺口的漏网）。

### 工程
- 版本 **v1.4.3**：dll `1E1594753FA1A7E0A9DB3DC6F0A1C445`、pck `57BF5CFD9E3BC25C1340FB3D4DC91640`，已装机（本地 > 工坊，游戏会加载本地这份）。**未上传工坊**（工坊条目当前处于人工审核队列，审核期间不再提交）。
- 这批改动已在 git 里留痕：基线 `v1.4.2`（`eb99456`），本次提交消息 `balance: 引墨/向渊行/展卷/丹青不渝/息壤/回响`，随时可 `git diff v1.4.2` 回看或 `git checkout v1.4.2 -- mods_src/ModSiChar/Cards/` 回滚。
## 2026-11-23

### 新增
- **3D 战斗立绘（`Skin3D/`，7 个文件 ≈ 2380 行）**：运行时用 `GltfDocument.AppendFromFile` 直接读 mod 目录下的 `assets3d/model.glb`（**不进 pck**），每个角色实例挂一个 `SubViewport`（默认 1536 × 宽高比 2.0）+ 正交相机，把 3D 画面贴到原版 `NCreatureVisuals.Bounds` 的矩形里；原版 Spine 立绘不销毁，只把 `Body.Modulate` 的 alpha 置 0 —— 位置 / 受击点 / 缩放 / 朝向逻辑全部照旧。结构逆向自工坊 mod `TyphlosFoolSkin`（作者 amin），只保留通用主干。
- **动作映射**：`NCreature.SetAnimationTrigger` 后缀把游戏状态机的 Idle / Hit / Attack 映射到 glb 片段（`idle` / `attack_1..5` / `hurt` / `die`）；`NCreature.StartDeathAnim` 单独接死亡（自定义骨架可能没有 Spine animator，游戏不会发 `Dead`）；攻击按「打出的攻击牌」计数（`CardModel.OnPlayWrapper` 前缀 —— 多段攻击牌在游戏里也只调用一次），支持 1.2s 连段窗口与 0.08s 连段过渡。
- **姿势过渡**：切动作前先抓当前姿势快照再交叉淡入，消除切换瞬间的「点跳」（设置里可关）。
- **镜头 / 朝向**：自动测量骨架包围盒取景，相机横向跟随髋骨（FollowMotion），脚底贴地、跳跃留头部空间；原版用 `Body.Scale.X` 取负表示转身，overlay 不是它的子节点，所以在 `ProcessFrame` 里手动镜像 `Sprite2D.FlipH`。
- **材质四套**：PBR / 三档假明暗（Stylized）/ 赛璐璐 Toon / Flat，含描边、色阶压缩、贴图亮度、环境光 / 主光 / 补光 / 曝光 / 亮度 / 对比度 / 饱和度；色阶图走 `assets3d/ramps`。
- **战斗语音（`VoiceService`）**：`assets3d/voice/{cn,jp,en,kr}/*.wav`，按前缀分池 —— 普通 `attack_1..5`、罕见 `combo/skill_1/skill_2/heavy`、稀有与先古 `ult`、受击 `hurt`；攻击概率默认 0.7、受击 0.6，全场单播放器（新语音打断旧的），攻击语音播放后 700ms 内不被受击打断（保护窗可调）。实测加载量 `cn=30 / en=42 / jp=42 / kr=42`。
- **模组设置新增三组**（同一张 `SiChar` 配置页，避免重复注册把 BGM 项覆盖掉）：`3D 战斗立绘`（启用 / 人物大小 / 取景余量 / 相机抬高 / 模型朝向 / 渲染分辨率 / 贴图亮度）、`战斗语音`（语种 / 启用 / 音量 / 攻击概率 / 受击概率 / 调试日志 / 保护时长）、`战斗动作`（姿势过渡 / 连段过渡时长）。滑块带 `Format`，语音子项用 `ConfigVisibleIf("EnableVoice")` 联动显隐；`Skin3DBridge` 订阅 `ConfigChanged` / `OnConfigReloaded`，改完即时同步到运行期。

### 修正
- **修复：敌人受击也会播放祀的受击语音**（玩家发现）。`MainFile.AnimationTrigger` 是 `NCreature.SetAnimationTrigger` 的后缀，而 **每个** NCreature 都会调它（敌人挨打、化物挨打、`DoomPower` 直接给生物发 `"Hit"`），原代码在这里无条件 `VoiceService.OnHurt()`，只靠 `overlay` 判空区分——overlay 只对祀存在，但语音调用在判空之外，于是全场任何生物受击都会播祀的受击语音。
  改法：新增 `MainFile.IsTargetCharacter(NCreature)`（按角色类名比对 `Config.TargetCharacter`），受击语音改为 `IsTargetCharacter(__instance) && trigger == "Hit"` 才播。版本 **v1.4.2**：dll `4989962A548D108C26AE39E60C42CA98`（335,360 B），已装机（游戏当时在跑，加载的是工坊副本，本地副本已更新，重启后生效）。

- **v1.4.2 已静默更新到创意工坊**（无更新说明、简介未动）。content：`SiChar.dll` `4989962A548D108C26AE39E60C42CA98`（335,360 B）、`SiChar.pck` 未变（`3492879D…`）、`SiChar.json` `v1.4.2`、`config.json`、`assets3d/`。上传日志 `bytes processed: 336490/336490`（只补 dll + json + config.json）、`Successfully uploaded … id 3833583546`、`No modifications were made to dependencies.`、`Failed to set` 0。备份 `workshop.json.bak-silent-v142-*`。
  内容：修复「敌人 / 化物受击时也会播放祀的受击语音」（`AnimationTrigger` 里新增 `IsTargetCharacter` 判定）。简介里的版本块仍是 `v1.4.1`（静默没动），下次带说明更新时一起改。
- 本地与工坊现在都是 `v1.4.2`，**下次改本地代码前先抬到 v1.4.3**。
- **工坊主展示图又变黑 → 重传 v5 预览 + 判定为 Steam 图片 CDN 侧问题**。本地 12 张预览复核全部正常（基线 JPEG、1200 宽、81–276 KB，远低于 Steam 1 MB 上限），条目右栏缩略图（PNG）能正常显示、只有画廊大图黑 → 典型的 `images.steamusercontent.com` / `steamuserimages` 拉不到图（国内网络/加速器问题，非资源损坏）。处置：全部预览重编码为 **1200 宽 / q85**（比 1280 更小更快）并改名 `_v5` 强制 Steam 重新生成图片 ID，上传日志 `Adding new preview file` ×12 + `Removing preview file` ×12、`Successfully uploaded`；changeNote 静默（None）。备份 `workshop.json.bak-prev-v5-*`。
  参考：[贴吧](https://tieba.baidu.com/p/5443286593)、[知乎](https://zhuanlan.zhihu.com/p/112357936)、[SteamWorkshopImageRepair](https://blog.gitcode.com/b32f83cf6cd561974bb6f41ca13c8012.html)。

### 工程
- **修复：工坊版 3D 立绘不生效（一直是 2D）**。玩家侧日志：`[SiChar] build v1.4.0 loaded from …workshop\content\2868840\3833583546\SiChar.dll`、`SiChar: voice loaded …`、`SiChar: 3D avatar initialized, target=Fool, res=2048` —— 初始化成功但 `target=Fool`。根因：`SkinConfig.TargetCharacter` 的**代码默认值写的是本体的 "Fool"**（当初逆向 TyphlosFoolSkin 时留下的），而角色匹配只从 `config.json` 或这个默认值来（`Skin3DBridge.ApplyToRuntime` 不覆盖 TargetCharacter）。本地 `mods/SiChar/config.json` 里写着 `SiCharacter` 所以本地一直正常；工坊包**没有带 config.json** → 走默认值 → 只对 Fool 挂 overlay，祀始终是 2D。
  改法：① `SkinConfig.TargetCharacter` 默认值改为 `"SiCharacter"`；② 顺带把取景默认值对齐调优后的值（`ViewportAspect 1.6→2.0`、`Scale 1→0.85`、`CameraPadding 2.2→2.6`、`CameraLift 0.55→1.0`）；③ **`config.json` 随包上传**（含光照/曝光/对比度等未进设置页的调优值），工坊版与本地表现一致。
  版本 **v1.4.1**：dll `417B0BB1E2C960A237C8EDF76A27F70E`（335,360 B）、pck 未变（`3492879D…`）。上传日志 `bytes processed: 336937/336937`（只补 dll + config.json，印证 Steam 按文件差异上传）。简介同步版本块 → v1.4.1、更新日志加 v1.4.1 一行；changeNote：「修复工坊版本的 3D 战斗立绘不生效…同时把调好的 3D 渲染配置随包附带」。备份 `workshop.json.bak-v141-*`。
- `SiChar.dll` **335,360 B**（`7F67022597F6B2DC63605CAFDC9AC2C0`）、`SiChar.pck` **40,121,088 B**（`3492879D7DB2B6F3949E7A5B01D86DFA`）、`SiChar.json` `v1.4.0`；新增 mod 目录下的 **`assets3d/`（53 MB）**：`model.glb` 21 MB、`idle/attack_1..5/heavy/hurt/die.glb` 各 1.4–5.0 MB、`ramps/`、`voice/{cn,jp,en,kr}`。**这些是磁盘文件、不在 pck 里** —— 发工坊时必须把 `assets3d/` 一起放进 `content/`，否则玩家只有 2D 立绘，日志里是 `没找到可用模型` 的警告。
- `config.json`（mod 目录，`SkinConfig.Load` 读）：`TargetCharacter = SiCharacter`、`ViewportAspect = 2.0`、`Scale = 0.85`、`FacingYawDegrees = 90`。
- 启动日志实测（本机 v0.113.1）：`[SiChar] build v1.4.0 loaded from …`、`patches installed: 37, none skipped`、`SiChar: 3D avatar initialized, target=SiCharacter, res=2048`、`SiChar: voice loaded by lang: cn=30, en=42, jp=42, kr=42`，无 `[SiChar]` 报错。
- **v1.4.0 已上架创意工坊**（含 3D 素材，带更新说明）。changeNote 原文：`【新增 3D 战斗立绘】…`（221 字：3D 立绘、战斗语音、模组设置三组，末尾注明「本次包体增大到约 93 MB」）。简介同步：版本块 → `v1.4.0`、内容量新增「3D 战斗立绘 / 战斗语音」两条、更新日志新增 `v1.4.0` 一行（简介 1982 → 2254 字）。
  content 目录 = dll + pck + json + **`assets3d/`（175 个文件、52.2 MB，已被上传器递归收录）**，整包 95,195,982 B；上传日志 `bytes processed: 81453806/95195982` 与 `48328162/95195982`（Steam 内容寻址分块，前一次 58.6 MB 只是补差），`Successfully uploaded … id 3833583546`、`No modifications were made to dependencies.`、`Failed to set` 0。复查：客户端缓存（00:20:24，5161 B）检出 `3D 战斗立绘` / `v1.4.0` / `专属遗物` / `安装与启用`。
- 3D 默认值按用户要求保持 **开启 + 渲染分辨率 1536**（`SiCharConfig.Enable3D = true` / `ViewportResolution = 1536`，无需改代码）；玩家侧首次进战斗会读 21 MB 的 `model.glb`，可能有一下卡顿。备份 `workshop.json.bak-v140-*`。
- 健壮性：4 个 Harmony hook 全部「先 `AccessTools.Method` 找，找不到/签名变了就只跳过这一条」；`SceneTree.ProcessFrame` 在 `TreeExiting` 退订；`OnFrame` 每次先 `IsInstanceValid`；`assets3d` 缺失时 `SkinLibrary.Initialize` 返回 false，整块 3D/语音安静跳过（不抛）。
## 2026-11-13

### 修正
- **节流额度能跨战斗减免（不该跨）**：`SiFuel._freeCharges` 原来是静态字段，只在 `SiRangXiPower.AfterCombatEnd` 里清零；但只有在「改造」给某张牌盖过章时才会存在那枚能力，普通一局里它根本不存在 → 额度一直留到下一场、下下场。改法：额度改由 `SiThriftPower` 的层数承载（`Amount` = 剩余次数），战斗结束能力随战斗清掉，天然不会跨战斗；`SiFuel.Pay` 真正省下燃料时 `PowerCmd.ModifyAmount(-1)`，扣到 0 自动移除。
- **状态栏能看到节流还剩几次**：`SiThriftPower` 之前是「隐身记账」的遗留能力（`IsVisibleInternal` 未覆盖、也没有任何地方 Apply 它）。现在由节流牌 `PowerCmd.Apply<SiThriftPower>(…, FreeHits, …)` 挂上，`PowerStackType.Counter` 直接把剩余次数显示在能力图标上，鼠标悬停有说明。
- **改造标记也会漏到下一场**：`SiFuel.RangXiCards` 里存的是牌实例，而牌组里的牌跨战斗复用；`SiRangXiPower` 随战斗清掉后标记还在，下一场那张牌会继续要求燃料。新增 `Patches/SiFuelResetPatch.cs`，在 `CombatManager.SetUpCombat` 之后 `SiFuel.ResetRangXi()`。
- **游戏 v0.113.0 / BaseLib 3.4.8 之后「补丁全体阵亡」：卡面描述报格式错误，剑、格挡、BGM、结算语音、二阶段音乐一起失效**。日志：`[ERROR] [SiChar] patch install failed: HarmonyException: Ambiguous match for HarmonyMethod[(class=MegaCrit.Sts2.Core.Combat.CombatManager, methodname=RemoveCreature, ...)]`，随后 `Localization formatting error! ... No source extension could handle the selector named "FuelFree"`。三个独立原因：
  1. `CombatManager.RemoveCreature` 在 v0.113.0 多了一个 **private** 的 `(Creature, CombatState)` 重载，而 `BossPhaseMusicPatches` 里只写了方法名 → Harmony 报 ambiguous → `PatchAll` 抛异常，**之后注册的所有补丁类全部没装**（剑击 / 格挡 / 受击弹开 / BGM / 结算语音 / Boss 二阶段 / 动画 / 卡面 `FuelFree` 注入都在里面）。改法：给该特性补上 `new Type[] { typeof(Creature) }` 并加 `Prepare()` 守卫；`ModInitializer` 从一次性 `PatchAll` 改成**逐类 `CreateClassProcessor(type).Patch()` + try/catch**，以后任何一个类对不上只跳过它自己，并打印 `patch class X skipped`，不再连坐。
  2. `AbstractModel.AfterDeath` 新增了 `CardModel? source` 参数（新签名 `(PlayerChoiceContext, Creature, CardModel?, bool, float)`），`SiDragonPower` / `SiSharedShadowPower` 的两处 override 因此 CS0115 编译失败，已同步。
  3. `CreatureCmd.Damage` 汇入底层的那条重载从 `(PlayerChoiceContext, IEnumerable<Creature>, decimal, ValueProp, Creature?, CardModel?, CardPlay)` 变成了 `(…, IEnumerable<DamageTargetData>?, decimal, …, ModifyDamageHookType)`。`SiWeaponDamageStrikePatch` 挂的是旧签名，`Prepare()` 判断失败后会**静默跳过** → 不走 `AttackCommand` 的攻击牌（如起笔）不再触发出剑。已改挂新重载并从 `DamageTargetData.target` 取目标。
- **卡面描述的 `{FuelFree:…}` 报错（本轮的可见症状）**：封印 / 爆发 / 枢转 / 画中争锋 / 添柴 等 5 张卡的描述用 `{FuelFree:无需息壤|消耗 1 张息壤}` 条件句，变量由 `CardFuelArgPatch` 在 `CardModel.AddExtraArgsToDescription` 后缀里注入。补丁类没装上时变量缺失，SmartFormat 直接把整句判成格式错误（卡面变成报错文本）。补丁恢复后即正常，无需改文案。
- **待机动画退回「只有代码呼吸」的静态帧（原因待确认，先加兜底与诊断）**：精灵的 idle 一直靠场景里的 `autoplay = "idle"` 起播，而 BaseLib 会在启动时把 `si_character_sprite.tscn` 自动转换成 `NCreatureVisuals`（日志 `Auto-converted 'res://SiChar/scenes/si_character_sprite.tscn' from Node2D to NCreatureVisuals`）：它把源场景的子节点逐个 `RemoveChild`/`AddChild` 搬到新的 `NCreatureVisuals` 上。只要这一步让 `AnimatedSprite2D` 的 `_Ready` 只在「还没进树」时跑过一次，`autoplay` 就再也不会触发，精灵会停在第一帧 —— 表现正是「待机变成只剩那条 3.6s 呼吸动画」。改法：`Visuals/SiSpriteAnim.cs` 新增每帧兜底 `EnsureIdleTick()`（由已有的 `NRun._Process` / `NTargetManager._Process` 两个驱动点调用，按 `Engine.GetProcessFrames()` 一帧只跑一次）：精灵没在播就把 `idle` 播起来；`die` 与已阵亡的角色跳过，避免尸体重新站起来。同时 `Play()` 对循环动画加了「已经在播就别重放」的守卫（`play()` 会重置当前帧进度）。`NCreature._Ready` 补丁里新增 `SiSpriteAnim.Track()` 登记需要看守的节点。
- **诊断日志**：进战斗后头 5 次采样（约 0.7s 一次）打印 `[SiChar][ANIM] sprite state #N: anim=… playing=… frame=…/96 fps=… speedScale=…`，兜底真正生效时打印 `[SiChar][ANIM] idle restored (was anim=… frame=…)`。下次出问题能直接看出是「没在播」「帧不动」还是「播的动画不对」。
- **游戏启动即退出（我自己引入的，已修）**：5 瓶新药水都继承了 BaseLib 的 `CustomPotionModel`，而它默认 `autoAdd = true`（`CustomPotionModel.cs:186`），构造时会走 `CustomContentDictionary.AddModel`，那一步要求类上带 `[Pool]` 特性 → 没有就抛 `Model ... must be marked with a PoolAttribute`。异常发生在 `ModelDb.Init` 实例化阶段（`OneTimeInitialization.ExecuteEssential`），直接把 `NGame.GameStartup` 干掉，表现为点开始就退出。日志原文：`System.Exception: Model SiChar.Potions.SiBatteryPotion must be marked with a PoolAttribute to determine which pool to add it to.`。改法：5 个药水类都补 `public SiXxx() : base(false)` —— 药水本来就列在 `SiPotionPool.GenerateAllPotions()` 里，不需要自动注册（遗物同理，一直传 false）。教训：**BaseLib 的 Custom*Model 构造器会注册模型，,列在池里的内容一律传 `autoAdd: false`**。
- **缘缘庄拼图：遗物描述界面取不到文本**：类名 `SiYuanYuanPuzzle` 推出来的 ModelId 是 `SI_YUAN_YUAN_PUZZLE`，而本地化里写的是 `SICHAR-SI_YUAN_PUZZLE.*`（少一个 YUAN）→ 标题/描述/风味三条键全部落空，弹窗里没有文字。已把 zhs/eng 三对键改名，并给遗物补了 `ExtraHoverTips`（`HoverTipFactory.FromCard<SiYuanYuan>()`），弹窗里点名的那张牌悬停可看。顺带写了自检脚本 `tools_tmp/_audit_loc_keys.py`：扫所有模型类、按类名推 ModelId、核对中英两套 JSON 的 `.title`（128 个类全过，只剩旧卡 `SiInkTrace` 缺英文标题）。
- **药水 / 遗物描述里的能量图标是空白**：`{Energy:energyIcons()}` 取的是 `potion.Pool.EnergyColorName`（= `POOL∴SICHAR-SI_POTION_POOL`），而 BaseLib 的 `CustomEnergyIconPatches` 只有当那个池实现了 `BigEnergyIconPath` / `TextEnergyIconPath` 才替换图标；`SiPotionPool` / `SiRelicPool` 都没实现 → 补丁放行，游戏去找 `ui_atlas.sprites/card/energy_pool∴…tres`（不存在）→ 图标空白。两个池都补上这两条路径，复用 `SiChar/art/si_energy_icon.png` 与 `images/packed/sprite_fonts/si_energy_icon.png`（和 `SiCardPool` 同一套资源）。
- **蓄石秘剂用不了（拖不动目标）**：药水的 `TargetType.AnyAlly` 在 `PotionModel.IsValidTarget` 里是「同阵营**且不是自己**」的判定（`target != Owner.Creature`），单人局根本没有第二个友方 → 没有任何合法目标，整瓶点不动。改成 `TargetType.AnyPlayer`（原版 54 瓶药水都用它）：拖给自己即可生效，联机时也能拖给队友。文案同步成「给予该角色…」。
- **火堆黑屏闪退（我方加固 + 现场证据）**：
  - 我方改动：`RestSiteCharacterArtPatch` 原先在 `NRestSiteRoom._Ready` 里**当场**往角色节点挂 Sprite2D，而这个后缀跑在 `NRun.SetCurrentRoom → NSceneContainer.SetCurrentScene → AddChildSafely` 的 NodeAdded 信号链里 —— 场景树正在换代时插节点会把 Godot 子树状态改到一半。现在改成 `Callable.From(...).CallDeferred()` 延后一帧再挂，并给整个后缀包 try/catch、加了两行 `[SiChar][REST]` 日志（下次崩能直接看出卡在我们之前还是之后）。
  - 现场证据：历史日志里只有两次在火堆崩过 —— 16:28 那次是 **God Mod** 的 `ApplyRestSiteTweaks` → `MissingMethodException set_SmithCount`（v0.113.0 删了这个 setter）；17:00 那次是 **Sts2Trainer**（本地 `mods/Sts2Trainer` 悬浮窗修改器）刚装上后的会话，无托管异常、WER 记录 `coreclr.dll / c0000005`；而 16:52 那次**既没装 God Mod 也没装 Sts2Trainer**，进火堆完全正常。也就是说这两次崩溃都只在「带悬浮窗类 mod」时出现。
- **火堆闪退第二轮定位**：`godot.log`（最新会话）里，前两次进火堆都正常打出了 `[SiChar][REST] rest site ready` + `dressing portrait`，**第三次**只打出 `rest site ready` 就断了（延后回调还没执行）——崩溃点落在「房间场景换代那一帧」里，我们的延后挂载还没轮到。该会话装了本地 `mods/Sts2Trainer`（悬浮窗修改器，往 `SceneTree.Root` 挂 UI），而 16:52 那次**没有任何悬浮窗类 mod** 的会话进火堆完全正常。本轮加固：延后回调里每步都打日志（`deferred callback fired` / `dressing` / `spine hidden` / `portrait attached`），SpineSprite 的查找从手写递归 `GetChildren + GetClass` 换成引擎自带 `FindChildren("*", "SpineSprite", true, false)`（少跨原生边界），全部 `IsInstanceValid` 守卫 + try/catch。
- **火堆闪退第三轮：面包屑探针**。已确认（`godot.log`，Trainer 已按要求禁用：`Skipping loading mod Sts2Trainer, it is set to disabled in settings`）崩溃点仍然在「房间场景换代那一帧」：本会话第一次进火堆，我们的六条 `[SiChar][REST]` 全部走完；第二次只打出 `room ready, queueing deferred dress` 就断，延后回调没轮到。新增临时探针 `Patches/SiSceneSwitchProbe.cs`：在 `NSceneContainer.SetCurrentScene` 前后各打一行 `[SiChar][SCENE] begin/done`，下一次崩溃就能区分是「AddChildSafely 信号链里（别的 mod 的 NodeAdded）」还是「SetCurrentScene 之后（游戏自身/其它 patch）」。
- 顺带撤掉两处上一批新增、且在非战斗界面会跑到的逻辑：遗物的 `ExtraHoverTips`（`HoverTipFactory.FromCard<SiYuanYuan>()`，会在遗物栏渲染时构建卡牌悬停）与电池 `PassesCustomUsabilityCheck` 里对 `Hand` 牌堆的访问（现在先检查 `CombatState != null`）。
- **火堆闪退第四轮：面包屑定位 + 逐帧代码只在战斗里跑**。最新 `godot.log` 拿到了完整的三行面包屑：
  ```
  [SiChar][SCENE] begin oldChildren=1 new=RestSiteRoom
  [SiChar][REST] room ready, queueing deferred dress
  [SiChar][SCENE] done new=RestSiteRoom
  （日志结束：延后回调没执行，进程没了）
  ```
  说明 `SetCurrentScene` 本身是正常返回的，崩溃落在**同一帧的 process 阶段**（延后回调在 idle 才刷）——这一段里跑的是各 mod 的 `_Process`，包括我们的「剑环绕 tick」和「待机兜底」。已在 `SiWeaponOrbit.TickAll` / `SiSpriteAnim.EnsureIdleTick` 里加「只在 `CombatManager.Instance.IsInProgress` 时工作」的守卫，非战斗时直接 `ClearAll()` 清静态表；理由：房间切换那一刻旧战斗场景正被 `RemoveChildSafely + QueueFreeSafely` 拆掉，这时按 index 遍历子节点找 `AnimatedSprite2D` 会踩到正在拆的树（原生层崩溃，托管层无异常）。
- **核对「上工坊那次」的包**（用户问的）：上传到 Steam 的是 v1.2.3（12:14 静默那次），`ModUploader-win-x64/SiCharWorkshop/content` 里仍是那一份：dll `E60C6A78324481D9835A68E0D489E3F9`（252,416 B）+ pck `C03F2C6E3AAFAB72A13E634ACC0DCB3E`（39,487,160 B）+ json `v1.2.3`，三件同一构建，包本身没有错配。但**当前游戏加载的是本地 v1.2.4**（日志 `Loading assembly DLL ...\mods\SiChar\SiChar.dll`），而 v1.2.3 里**还没有**这 4 遗物 5 药水（那是 15:47 的本地 v1.2.4 才加的）——所以「工坊那次是否有问题」可以做一个干净的 A/B：把本地祀关掉、让工坊 v1.2.3 加载，再进一次火堆。
- **火堆闪退第五轮：按用户推测做 BGM 的 A/B**。工坊 v1.2.3 也会崩，而 v1.2.3 相对 v1.2.2 的音频改动只有一条：`SiMusicController` 在 `NRunMusicController.UpdateMusic` 的 Harmony 后缀 `ReassertDuck()` 里调 `NRunMusicController.StopMusic()`。这是**重入**：`UpdateMusic` 自己正在 `_proxy.Call(_updateMusicCallback, …)`，我们的后缀又对同一个 proxy 发 `stop_music` 并 `UnloadActBanks()`（把刚加载的 act bank 卸掉）。结合崩溃点（`[SiChar][SCENE] done new=RestSiteRoom` 之后、同一帧 process 阶段，也就是进房间后游戏再调一次 `UpdateMusic` 的时刻），这条路径嫌疑很大。
  本轮把 `StopGameBgm` 常量设为 `false`：所有 `NRunMusicController.StopMusic()` / `RestoreGameMusic()` 调用直接短路，退回 v1.2.2 的行为（只把原版 BGM 音量压到 0，不动曲目、不卸 bank）。这是单变量 A/B：如果火堆不崩了，就确认是这条；确认后我会改成「开战时 `CallDeferred` 停一次 + 只调 `NAudioManager.StopMusic()` 不卸 bank」的安全实现。
- **火堆闪退最终定位（已由用户实测确认）**：关掉 `StopGameBgm`（即不再调 `NRunMusicController.StopMusic()`）后火堆恢复正常 —— 根因就是 v1.2.3 里那条**重入**：在 `NRunMusicController.UpdateMusic` 的 Harmony 后缀里，趁 `UpdateMusic` 自己还在 `_proxy.Call(_updateMusicCallback, …)` 时对同一个 FMOD proxy 再发 `stop_music`，并顺带 `UnloadActBanks()` 把刚加载的 act bank 卸掉。崩溃点正好是「从战斗房进火堆、房间装好后再调一次 UpdateMusic」那一帧。
- **安全版实现（已写好，默认关闭）**：`StopGameMusic()` / `RestoreGameMusic()` 一律 `Callable.From(...).CallDeferred()` 延后到帧末；停原版 BGM 改用 `NAudioManager.StopMusic()`（只停事件，不卸 bank、不清 `_currentTrack`），恢复时帧末再 `NRunMusicController.StopMusic() + UpdateMusic()`。开关常量 `StopGameBgm` 保持 `false`，确认稳定后再打开。
- **双 BGM 的处理：改用「延后停事件 + 每帧重压音量」**（用户反馈 `SetBgmVol(0)` 仍能听到原版）。做法：
  1. `StopGameBgm` 打开，但停音乐改成 `Callable.From(SilenceGameMusicDeferred).CallDeferred()` 里的 `NAudioManager.StopMusic()`——只停 FMOD 事件，不卸 bank、不清 `_currentTrack`，因此不会重蹈 v1.2.3 那条重入；
  2. 新增 `SiMusicController.TickDuck()`，挂在已有的每帧驱动点（`NRun._Process` / `NTargetManager._Process`）上，节流 200ms 把原版 BGM 音量重新压回 0 —— 游戏在房间切换 / 设置刷新（`NGame.cs:675` 会用 `SettingsSave.VolumeBgm` 重设）时会把音量推回去，这正是「双 BGM」的来路；
  3. 退场恢复：`RestoreGameMusic()` 延后执行 `NRunMusicController.StopMusic() + UpdateMusic()`，此时不在它自己的调用栈里。
- **第二次尝试（延后停事件）仍然崩 → 真正的原因不是重入，是 `UnloadActBanks`**：`NRunMusicController.StopMusic()` 除了发 `stop_music`，还会 `UnloadActBanks()` 把当前 act 的 FMOD bank 卸掉；下一间房（火堆）的 `UpdateMusic → LoadActBank` 拿着已卸载的 bank 去起播，原生层直接崩（崩溃点仍是 `[SiChar][SCENE] done new=RestSiteRoom` 之后那一帧）。所以 `CallDeferred` 并不能救它——两次崩的版本都只是「不同的时机调了同一个 `StopMusic`」。
- **结论**：**不再调用 `NRunMusicController` 的任何停止接口**（`StopGameBgm = false`）。当前只保留 `TickDuck()`：每 200ms 把原版 BGM 音量压回 0（不碰曲目、不碰 bank、不重入），这是已知稳定路径。若要彻底静音原版，下一步只能走「只停 FMOD 事件（`NAudioManager.StopMusic`）+ 反射清 `_currentTrack` 后 `UpdateMusic` 重播」这条不卸 bank 的路线，等确认后再做。
- **按用户要求：不再动原版 BGM 的曲目**。把 `SiMusicController` 里所有 `NRunMusicController` 调用（`StopGameMusic` / `SilenceGameMusicDeferred` / `RestoreGameMusic` / `RestoreGameMusicDeferred`）连同类里的 `StopGameBgm` 常量**整段删除**，代码里已经不存在任何「停原版 BGM」的路径。保留的只有音量控制：`Play` 里的 duck tween、`ReassertDuck`、以及新增的 `TickDuck()`（每 200ms 压回 0）。这条路径自 v1.2.2 起一直用、从未崩过。
- 版本号 `v1.2.4` → **v1.2.5**（本地与工坊目录已同步；工坊条目本身仍是 v1.2.3，未重新上传）。pck 未变（`99ED5C02…`，本轮只改 C# 与 manifest）。

- **Boss 二阶段 BGM「没了」的排查**：从 23:38 的日志看，切曲**确实发生了** —— `boss phase 2 detected, switching to boss.ogg` → `playing boss.ogg`，音量也在爬（`vol now=-18.1 → target=-16.8`）。但它出现在**战斗最后二十来行**（紧随其后就是胜利），加上换曲用默认 2s 淡变（旧曲淡出 2s + 新曲淡入 2s），前半段几乎听不见，听感就是「没有二阶段曲」。
  修法两条：① `SiMusicController.Play` 增加淡变覆盖参数，二阶段切曲改用 **0.7s**（`Play(Phase2Track, 0.7f)`）；② 新增 `SiBossPhaseMusic.Tick()`（0.4s 节流），挂在已有的每帧驱动点上，不再只依赖「血量变化 / 生物移除 / 回合结束」三个钩子——靠 power 计数、召唤、变身进入二阶段的 boss 也能及时切。
- **顺带确认 BGM 三成音量是生效的**：日志 `[SiChar][BGM] volume cfg=0.48 targetGain=0.144 targetDb=-16.8` 与每 2 秒的 `vol now=-16.8 target=-16.8` 对得上（0.48 × 0.3）。之前听感变响是**原版 BGM 满音量**叠上来的那一路。

- **「BOSS 二阶段没 BGM」再定位：切曲是好的，问题是**混音**。两份日志里两家 boss（永世沙漏、乐加维林族母）都完整走过 `boss phase 2 detected → playing boss.ogg`，音量也在往目标爬；但原版 BGM 现在压不住（只能调音量、对已在播的 FMOD 事件无效；停事件会 `UnloadActBanks` 直接崩），所以原版老板曲以满音量盖着我们的曲子——`VolumeScale = 0.3`（-16.7 dB）时听感就是「二阶段没有 BGM」。`boss.ogg` 素材本身不小声（ffmpeg volumedetect: mean -9.9 dB, max 0 dB），所以不是资源损坏。
  改为 `VolumeScale = 0.75`（约 -2.5 dB）：略低于原版、能听清。若仍被盖住，可再抬到 1.0；想彻底干净只能再碰「停原版事件」，而那有崩溃风险。

- **Boss 二阶段「只有原版 BGM」的真正原因：交叉淡化让新曲根本没开始播**。用户反馈的关键差异是「一阶段有声音、二阶段只剩原版」——同一音量下说明不是混音，而是二阶段那条 `boss.ogg` **没在播**。链路：换曲走 handoff（旧曲淡出 2s + 新曲淡入）时，ModAudio 的播放器池同时占着两个节点；BaseLib 只在节点 `TreeEntered` 时执行 `player.Play(0f)`，池里复用的节点若没能再进一次树，就永远不会开始播放——我们的 `VolumeDb` 淡入照跑、日志照打「playing boss.ogg」，但耳朵里是静音。
  修法：① 换曲回到**硬切**（先 `StopImmediately()` 释放旧播放器，再取新播放器），去掉 handoff；② 拿到播放器后显式兜底 `if (!player.IsPlaying()) player.Play(0f);`；③ `VolumeScale` 回到 **0.3**（一阶段在 0.3 下本来就能听见，说明够用，之前抬到 0.75 是为了对抗「被原版盖住」的误判）。

- **换曲改为「先淡出、再淡入」（用户指定：不要交叉淡化）**。实现要点：
  - `Play` 拆成两段：`Play`（决定换不换）+ `StartTrack`（取播放器、设循环、从静音淡入）。
  - 换曲时把当前播放器交给 `_fadingOut`，用 `SwitchFadeSeconds = 0.8s` 淡到 0，**淡完的回调里才** `Release` 旧播放器并 `StartTrack` 新曲（`FadeSeconds = 2s` 淡入）。整个过程中池里最多只有一个「在场」播放器，绕开「两个节点复用、`TreeEntered` 不触发、新曲静音」那个坑。
  - `_gen` 代次令牌：淡出期间又被 `Play`/`Stop` 打断时，迟到的启动回调直接作废（否则会出现「战斗结束后突然响起上一场的 BGM」）。
  - `Stop`/`StopImmediately` 会回收 `_fadingOut`，避免挂着一个淡出到一半的播放器。
  - 音量仍由 `ModAudio` 的 `volumeMult: VolumeScale(0.3)` 管，玩家拖「音乐」滑块时 `UpdateVolumes` 会继续按三成缩放。

### 数值
- **薪尽：费用 0 → 1**。`Cards/SiKindling.cs:23` 的 `base(0, CardType.Skill, Uncommon, TargetType.Self)` 改为 `base(1, …)`，升级效果一字未动（`CardsVar(2)` → 3，`OnUpgrade` 仍只 `UpgradeValueBy(1)`），即「1 费：弃 1 张牌，将 2 张息壤加入手牌；升级 3 张」。理由：0 费等于「不要能量、不要命中」的免费息壤产地，与灌壤（要打中、产出进抽牌堆）的分工失衡；改 1 费后两者的取舍落在「费 vs 手牌 + 命中」上。卡面文案里没有费用数字（`SICHAR-SI_KINDLING.description`），本地化无需改动。

### 文案
- **节流（能力）**：`SICHAR-SI_THRIFT_POWER` 中英都改成「接下来{Amount}次需要消耗[gold]息壤[/gold]的牌，可以不消耗[gold]息壤[/gold]直接打出。」（旧文案是「下一次…少消耗{Amount}张」，与现在的整笔免除不符）。

### 新增
- **4 件遗物 + 5 瓶药水**（图标用你给的原图；中英双语；遗物进 `SiRelicPool`，药水进 `SiPotionPool` 并随角色池参与掉落）：
  - **简易镇痛药膏** `SiPainOintment`（罕见遗物）：每次消耗 1 张燃料（息壤 / 墨壤）获得 2 点格挡。挂 `AfterCardExhausted`，只认 `SiFuel.IsFuel` 的牌。
  - **重息壤龙泡泡** `SiDragonBubble`（稀有遗物）：需要消耗息壤的攻击牌 +5 伤害。`ModifyDamageAdditive` 保持纯函数（只读卡型 + `SiFuel.RequiresFuel`，不写状态，联机预览不会分叉）。
  - **宏运连连乐·福气款** `SiLuckyScratch`（罕见遗物）：`AfterObtained` 时按 20% / 50% / 30% 给 50 / 100 / 300 金币（卡面不写概率），随机数走 `PlayerRng.NonCombatGeneration`。
  - **缘缘庄拼图** `SiYuanYuanPuzzle`（稀有遗物）：第 3 回合开始时把 1 张缘缘庄加入手牌，`EnergyCost.SetThisTurnOrUntilPlayed(0)` 只免这一回合。
  - **清炖息壤球** `SiXirangSoupPotion`（普通药水）：将 2 张息壤加入手牌。
  - **游人酒** `SiWandererWinePotion`（普通药水）：`CardPileCmd.AutoPlayFromDrawPile(…, 2, CardPilePosition.Random, false)` 从抽牌堆随机打出 2 张。
  - **瓶装脆蔗汁** `SiCaneJuicePotion`（普通药水）：随机 1 个化物 `AddStacks(WithBonus(3))`。
  - **蓄石秘剂** `SiStoneElixirPotion`（罕见药水，可指定友方）：挂新能力 `SiStoneElixirPower`（层数 = 剩余次数，2 层），每次该角色回合开始给 8 层活力后减 1 层。
  - **中容武陵电池** `SiBatteryPotion`（普通药水）：获得 3 点能量。
- **图标资源**：遗物 `SiChar/art/si_relic_*`（81×69 图标 + 白色描边 + 256 大图）、药水 `si_potion_*`（128 图标 + 256 大图），由 `tools_tmp/_make_item_art.py` 从提供的原图裁 alpha 包围盒后等比缩放生成；遗物图标走 `PackedIconPath`/`PackedIconOutlinePath`/`BigIconPath` 直接指向 PNG，药水走 `CustomPotionModel.CustomPackedImagePath` / `CustomLargeImagePath`，都不需要往游戏图集里塞 `.tres`。
- **本地化**：新增 `localization/{zhs,eng}/potions.json`（各 15 键），`relics.json`、`powers.json` 追加条目。

### 变更
- **中容武陵电池重做**：普通 → **罕见**；效果从「获得 3 点能量」改成「消耗手牌中的 1 张[gold]息壤[/gold]，获得 3 点能量」。手里没有息壤时整瓶不可用（`PassesCustomUsabilityCheck`），避免白喝；烧牌走 `CardCmd.Exhaust`，所以「简易镇痛药膏」这类「消耗息壤时」的遗物照常触发。
- **祀的遗物 / 药水只对祀生效**（核对，无需改动）：`SiRelicPool` / `SiPotionPool` 都是 `IsShared => false`，并挂在 `SiCharacter.RelicPool` / `PotionPool` 上；引擎取内容的两个入口是 `RelicGrabBag.Populate`（`SharedRelicPool` + `player.Character.RelicPool`）与 `PotionFactory`（`player.Character.PotionPool` + `SharedPotionPool`），别的角色压根看不到这几个池。
- **我方 BGM 播放时把原版 BGM 真正停掉**：原来只 `NAudioManager.SetBgmVol(0)`，FMOD 事件其实还在跑，房间切换 / Progress 参数一变就被推上来，听起来是两首叠在一起。现在 `SiMusicController` 在开播、以及 `ReassertDuck`（`NRunMusicController.UpdateMusic` 后缀）里调 `NRunMusicController.StopMusic()` —— 走它而不是 `NAudioManager.StopMusic()`，是因为它会把自己的 `_currentTrack` 清空，之后 `UpdateMusic` 才会重新判定；否则「同曲不重播」的短路会让原版 BGM 一直哑着。我方退场时调 `UpdateMusic()` 把原版接回来。
- **祀的 BGM 音量压到原来的三成**：`Audio/SiMusicController.cs` 新增 `VolumeScale = 0.3f`，播放时把 `volumeMult: VolumeScale` 交给 `ModAudio.PlaySound`，曲目音量 = 设置里「音乐」音量 × 0.3。没有选择播完再改 `volume_db` 的做法，是因为 BaseLib 会把这条曲子的缩放写进 `VolumeModDb`（`tmp/baselib/ModAudio.cs:262`），玩家之后拖「音乐」滑块时 `UpdateVolumes()` 仍按三成重算；事后手改 `volume_db` 会被下一次 `UpdateVolumes()` 推回 100%。
- **BGM 渐入 / 渐出 2 秒**：`FadeSeconds` 1.2 → **2.0**；淡变从 `TweenProperty("volume_db")` 改成按**线性增益**插值（新 `FadeVolume` / `SetGain`，正弦缓动）。分贝是对数刻度，从 -60dB 线性升到目标值前 0.2 秒听感就已过半，会「一下子冒出来」；改按振幅插值 + `Sine / InOut` 才是均匀爬升。`gain <= 0.0001` 时仍夹到 `SilentDb`，避免把 `Mathf.LinearToDb(0)` 的 -∞ 写进 `volume_db`。`Stop()` 的淡出同样走 `FadeOutAndRelease`（淡完才 `Stop` + `RemoveChildSafely` 还池）。
- **换曲改为交叉淡化**：Boss 一阶段 → 二阶段切曲时不再 `StopImmediately` 硬断——旧曲自己淡出 2s 后还池，新曲同时淡入（`Play` 里的 `handoff` 分支）。换曲时也不再重放「压 FMOD」那条 tween：原版 BGM 这时早已在 0，从设置值再推一遍等于把它重新放出来响 2 秒。
- **换曲失败不再永久静音原版 BGM**：`ModAudio.PlaySound` 返空（资源缺失 / 主音量 0）时把 FMOD 的 BGM 音量还回设置值；交叉淡化路径下旧曲已经淡出、FMOD 也已压到 0，还回去才不会让整局没有背景音乐。

### 工程
- （本轮早先的 v1.2.1 构建）编译 0 错误（83 条既有警告 CS8632/CS8600/CS8603）；dll `D2CF8C57AC8044D81E2AA7AADB9A1A2F`（250,368 B，含 idle 兜底与诊断日志）。
- pck 未重新导出（`ECB7562D05F9AB2C373EB774388012E0`，39,486,984 B）：本次只动 C# 与 manifest，`GodotSiChar` 下无任何资源改动。
- 版本号 `v1.2.0` → `v1.2.1`（源 `mods_src/ModSiChar/SiChar.json` 与装机副本同步）：本地版本必须高于工坊副本（v1.2.0），否则日志报 `Steam version is greater than local version` 并禁用本地版。
- 装机：dll 由 csproj 的 `CopyModToGame` 目标自动拷到 `D:/steam/steamapps/common/Slay the Spire 2/mods/SiChar/`，源与装机副本 md5 一致（游戏未运行）。
- 本轮未推送创意工坊，等验收后再定；届时 `changeNote` 需重写，`title` / `description` / `tags` / `dependencies` 置 `null`。（**后来已推翻**：实际上传时把 `dependencies` 置 `null` 会被当成空数组、直接把 BaseLib 依赖删掉，正确做法见下方「v1.2.2 已推送创意工坊」与「上传器 null 语义」两条。）
- **v0.113.0 / BaseLib 3.4.8 适配版**：编译 0 错误 0 警告（增量构建）；dll `5C4FDC877D9B3D2F8FA16F6A9345FE07`（251,392 B），pck 未变（`ECB7562D…`，本次无资源改动）。日志实测（本机 v0.113.0 + BaseLib 3.4.8）：`[SiChar] patches installed: 23, none skipped`，卡面不再出现 `FuelFree` 格式错误。
- **manifest**：`version` v1.2.1 → **v1.2.2**；`min_game_version` v0.111.0 → **v0.113.0**；BaseLib 依赖 `min_version` v3.4.7 → **v3.4.8**（新代码直接依赖 v0.113.0 的 `AfterDeath` 与 `CreatureCmd.Damage` 签名，旧版本装上也跑不起来）。
- 装机：本地 `mods/SiChar/` 由 csproj 自动覆盖；工坊目录 `workshop/content/2868840/3833583546/` 仍是临时覆盖（dll/json 已同步为本版，pck 未动，原文件备份 `SiChar.dll.bak-20261113-0957`）。
- **v1.2.2 已推送创意工坊**（条目 3833583546，public）。content 三件：`SiChar.pck` `ECB7562D05F9AB2C373EB774388012E0`（39,486,984 B，未变）、`SiChar.dll` `5C4FDC877D9B3D2F8FA16F6A9345FE07`（251,392 B）、`SiChar.json` `v1.2.2`；Steam 侧上传总量 39,738,865 B。changeNote 426 字（v1.2.2，含 v0.113.0 适配 / 薪尽 1 费 / BGM 三成 + 2s 渐变 / 待机兜底），原文另存 `SiCharWorkshop/changeNote-v1.2.2.txt`。
- **踩坑（上传器 null 语义，重要）**：第一次按「只改要改的字段」把 `title` / `description` / `visibility` / `tags` / `dependencies` 全置 `null` 上传（README 写的是「null 或删除 = 保持不变」），结果上传器**把 BaseLib 依赖删掉了**（日志 `Removed dependency on 3737335127`），成功提示里标题是空串（`Successfully uploaded '' to the workshop`）。随即用完整元数据补传一次（title / 847 字长简介 / `visibility: public` / `dependencies: [3737335127]` 全部显式写回），并从 Steam 客户端缓存（`userdata/<id>/ugcmsgcache` 里那条 10:15 的 `cachedmsg`）核到页面标题仍是「祀 · 终末地联动角色｜84 张卡 · 息壤/墨痕/化物」、简介仍是 847 字原文。结论：**`dependencies` 必须显式写数组，`title`/`description` 也宁可带上原值，只有 `changeNote` 适合单独提交**；此后 `workshop.json` 保持完整字段（不再用 null）。
- 简介未动：仍是 11-11 恢复的那版（正文里写着「Mod 版本：v1.2.0 / 游戏版本：v0.111.0 / BaseLib v3.4.7」）。按用户要求没有改；需要同步版本号时再单独确认。
- **节流 / BGM / 参考源码整理版（v1.2.3）**：编译 0 错误 87 警告；dll `E60C6A78324481D9835A68E0D489E3F9`（252,416 B），pck `C03F2C6E3AAFAB72A13E634ACC0DCB3E`（39,487,160 B，改动本地化 `powers.json` 后重新导出，比上版 +176 B）。已装机到 `mods/SiChar/` 与工坊目录（pck/dll/json 三件同步，json `v1.2.3`）。
- **参考源码单独归档**：游戏本体 v0.113.0 / v0.111.0 与 BaseLib v3.4.8 / v3.4.7 的反编译源码，连同 `sts2.xml` 官方注释，整体搬到 `E:\ai\STS2参考源码\`（`sts2-v0.113.0/` 3888 个 .cs、`sts2-v0.111.0/` 3542、`BaseLib-v3.4.8/` 513、`BaseLib-v3.4.7/` 1），附 `README.md` 写明生成命令（`ilspycmd -p`）与查 API 经验；仓库内留 `docs/参考源码位置.md` 指路。原先的 `game_decomp/`、`tools_tmp/decomp_v113/`、`tools_tmp/decomp_baselib348/` 已不在仓库里。
- v1.2.3 已**静默**推送创意工坊（2026-11-13 12:14，未写更新说明、未改标题/简介/可见性）：content = pck `C03F2C6E3AAFAB72A13E634ACC0DCB3E`（39,487,160 B）、dll `E60C6A78324481D9835A68E0D489E3F9`（252,416 B）、json `v1.2.3`。上传日志里的 `Added dependency on 3737335127` 说明 BaseLib 依赖此时其实是缺失状态（10:13 那次补传没把它写回去），本次重新挂上。
- **遗物 / 药水包（v1.2.4）**：编译 0 错误；dll `C48748CB2E8EB0D5DC4BDC23F8408D0E`（263,680 B），pck `5EFC319E16F014ED737DECEBAE13E784`（40,100,976 B，新增 22 个资源导入后重导）；已装机到 `mods/SiChar/` 与工坊目录（json `v1.2.4`）。资源自检：headless 载入 pck，12 张新贴图全部存在（81×69 / 128×128 / 256×256），三张本地化表 JSON 解析正常（potions 15 / relics 18 / powers 110+103 键）。
- **药水没有 flavor 字段**（只有 `RelicModel.Flavor` 挂在遗物上），所以药水的小字风味文本用 `[i]…[/i]` 接在 description 第二行；游戏用 Godot `RichTextLabel`（`BbcodeEnabled = true`），斜体标签能渲染。若哪天发现标签被当字面量显示，把这段改成纯文本即可。
- 顺带记下两条口径：**简易镇痛药膏**把「消耗息壤」理解为「任意燃料被消耗」（含墨壤、含非付费途径的消耗）；**重息壤龙泡泡**判定的是「这张牌是否需要消耗息壤」，所以被节流免掉燃料的那一次打出同样吃 +5。
- **启动崩溃修复后重编**：dll `09D568AEE38601365D9CDC6FA3BE832C`（263,680 B，仅加构造器，pck 不变 `5EFC319E…`），已同步到 `mods/SiChar/` 与工坊目录；manifest 仍 `v1.2.4`。
- **遗物/药水修正重编**：dll `116D9734123C467F3B5C7ADC96C7988B`（264,704 B），pck `EE458AEB3695CDE06676A9F1AEFC7741`（40,101,120 B，本地化改动后重导）；已同步 `mods/SiChar/` 与工坊目录，manifest 仍 `v1.2.4`。
- **蓄石秘剂 / 火堆重编**：dll `B0C5CD1EA8C44CF12B63F579893796DD`（265,216 B），pck `99ED5C020411EA599DC4F98D8E4F8361`（40,101,120 B）；已同步本地与工坊目录，manifest 仍 `v1.2.4`。
- **火堆加固重编**：dll `8CFF54590ECDAF7B2798A5792FE8CCAC`（266,240 B，pck 未变 `99ED5C02…`）；已同步本地与工坊目录。
- **探针版**：dll `862C110902DAFF82EBF4606C296137F4`（267,264 B，pck 未变 `99ED5C02…`）；已同步本地与工坊目录。
- **逐帧守卫版**：dll `3374E3BABB4DE279EE1DE174753B4553`（267,264 B，pck 未变 `99ED5C02…`）；已同步本地与工坊目录。
- **BGM A/B 版**：dll `ECC365702E0442DD97E311F331617723`（267,264 B，`StopGameBgm = false`，pck 未变 `99ED5C02…`）；已同步本地与工坊目录（工坊条目本身仍是 v1.2.3，未重新上传）。
- **安全版 BGM（开关仍为 false）**：dll `BA5CA9A5CDA71E9291D5C6D4A01D4676`（267,264 B，pck 未变 `99ED5C02…`）；已同步本地与工坊目录。
- **双 BGM 修复版**：dll `D5209AF4D08E400EFC085E96618FCEB8`（267,776 B，`StopGameBgm = true` + `TickDuck`，pck 未变 `99ED5C02…`）；已同步本地与工坊目录。
- **回退到稳定版 + 每帧压音量**：dll `EC0B4301CFEAED5C9594EC587AB74C31`（267,776 B，`StopGameBgm = false`，`TickDuck` 保留；pck 未变 `99ED5C02…`）；已同步本地与工坊目录。
- **v1.2.5（不再动原版 BGM）**：dll `76AC838C58978040796C32AD9BEEC3E`（267,264 B），pck `99ED5C020411EA599DC4F98D8E4F8361`（40,101,120 B）；已同步本地与工坊目录。
- **v1.2.5 已推送创意工坊**（条目 3833583546，public）。content 三件：`SiChar.pck` `99ED5C020411EA599DC4F98D8E4F8361`（40,101,120 B）、`SiChar.dll` `76AC838C58978040796C32AD9BEEC3E`（267,264 B）、`SiChar.json` `v1.2.5`。changeNote 351 字，只提两件事：**新增 4 遗物 + 5 药水** 与 **【修复进入火堆时黑屏闪退的bug】**（原文另存 `SiCharWorkshop/changeNote-v1.2.5.txt`）。上传日志：`No modifications were made to dependencies.` + `Successfully uploaded '祀 · 终末地联动角色｜84 张卡 · 息壤/墨痕/化物' ... id 3833583546`。标题 / 847 字简介 / 依赖都按线上原值显式提交，Steam 客户端缓存（`ugcmsgcache` 18:21:41 那条）复核标题与简介未变。
- 提示：本地与工坊现在都是 `v1.2.5`。**下次改本地代码前记得先把 manifest 抬到 v1.2.6**，否则会出现「同版本/工坊更新」把本地副本顶掉的情况。
- **Boss 二阶段 BGM 修复版**：dll `47DAD7FA6480D6C2C985AC4F3E694722`（267,776 B，本地 v1.2.6）；工坊仍是 v1.2.5。
- **混音调整版**：dll `AC0F22AC6332D94F1A287F1F5EB26C90`（267,776 B，`VolumeScale = 0.75`，本地 v1.2.6）；工坊仍 v1.2.5。
- **换曲硬切 + 显式起播版**：dll `370ED90187475F56A4D048E7B2B41586`（267,776 B，本地 v1.2.6）；工坊仍 v1.2.5。
- 换曲的旧曲淡出时长按用户要求 `0.8s → 2s`（与淡入一致，`SwitchFadeSeconds = 2f`）。
- **顺序淡出/淡入版**：dll `854B1465B5E5B659AA5DD9195CD17E33`（268,800 B，本地 v1.2.6；工坊仍 v1.2.5，本轮只装本地）。
- **v1.2.6 已静默上线创意工坊**（条目 3833583546；未写更新说明、未改标题/简介/可见性/依赖）。content 三件：`SiChar.dll` `854B1465B5E5B659AA5DD9195CD17E33`（268,800 B）、`SiChar.pck` `99ED5C020411EA599DC4F98D8E4F8361`（40,101,120 B，与 v1.2.5 相同）、`SiChar.json` `v1.2.6`。上传日志：`No modifications were made to dependencies.` + `Successfully uploaded ... id 3833583546`；Steam 客户端元数据缓存 12:43:54 复核标题与 847 字简介未变。内容差异：v1.2.5 → v1.2.6 只有 BGM 相关（换曲改「先淡出 2s、再淡入 2s」、Boss 二阶段曲硬切并显式 `Play(0f)` 起播、每 0.4s 的相位兜底探测、音量诊断日志）。
- 注意：本地与工坊现在都是 `v1.2.6`，**下次改本地代码前先把 manifest 抬到 v1.2.7**。Steam 的 `workshop/content/...` 缓存目录仍是 v1.2.5（客户端下次校验时才会拉新），属正常。
- **创意工坊主页说明补上新增内容**（用户要求）。`workshop.json` 的 description 847 → 1418 字，新增两块并顺手对齐版本信息：
  - `[h2]专属遗物[/h2]`（简易镇痛药膏 / 重息壤龙泡泡 / 宏运连连乐·福气款 / 缘缘庄拼图）、`[h2]专属药水[/h2]`（清炖息壤球 / 游人酒 / 瓶装脆蔗汁 / 蓄石秘剂 / 中容武陵电池），末尾注明「只出现在祀的专属池里」；
  - 内容量列表把「独立遗物池」改成「6 件专属遗物 + 5 瓶专属药水」；版本块 v1.2.0/v0.111.0/BaseLib v3.4.7 → **v1.2.6 / v0.113.0 / v3.4.8**；更新日志补 `v1.2.6` 一行（新增 4 遗物 5 药水、修火堆闪退、修 Boss 二阶段 BGM）。
  - changeNote 保持空（静默，不产生更新说明条目）。上传后**重新查询一次**条目，Steam 客户端缓存（`ugcmsgcache` 22:37:42，2259 → 3470 B）里已能检出 `专属遗物` / `简易镇痛药膏` / `专属药水` / `中容武陵电池` / `v1.2.6`，确认描述已落到线上。备份：`workshop.json.bak-desc-20261114-2236`。
- **创意工坊展示图「又没了」的机制**（从 `ModUploader.exe` 字符串里挖出来的）：上传器按**文件名**同步 `previews/` 目录 —— 名字变了才打 `Adding new preview file: …` / `Removing preview file: …`，名字没变就完全不动 Steam 上那一份。所以原地重传同一批文件**修不了**已经丢/变黑的图（v1.2.5、v1.2.6 两次重传日志里一条 Adding 都没有）。处理：把 8 张预览从 `_v3` 改名为 `_v4`（内容不变）后重传，日志确认 `Adding new preview file` ×8 + `Removing preview file` ×8，全量重建；图片属性复核为基线 JPEG、1280 宽、212–346 KB、sRGB 无 ICC，`image.png` 512×512 PNG。备份在 `tools_tmp/previews_bak_20261114-2232/`。以后改展示图一律换后缀（_v5/_v6）强制重收。
- **「订阅了却显示未勾选 / mod 不生效」的根因定位**（游戏本体的 mod 加载逻辑，不是我们的代码）：
  - `ModManager.cs:481-547` `RemoveDisabledMods()`：同一个 `id` 同时存在于 `mods/`（local）与 Steam 工坊时，按版本比较只留下一个 —— 版本**相同**时**禁用 Steam 工坊那份**（`DisabledDuplicate`，`ModManager.cs:519`）；本地版本更高同样禁用工坊那份（`:527`），工坊更高则禁用本地（`:533`）。
  - `ModManager.cs:290-298`：每帧启动后重建 `settings.mod_list`，但算 `IsEnabled` 时**只按 id 查**（`FirstOrDefault(m => m.Id == id)`，**不看 source**），于是 local 条目和 workshop 条目的开关会互相污染；旧的 local 条目（哪怕目录已删、还没被这次重建清掉）里的 `is_enabled=false` 会被写进 workshop 条目，且重建后**永久生效**。
  - `NModMenuRow.cs:165` 的勾选状态 = `!SettingsSave.ModSettings.IsModDisabled(Mod)`；`:176` 把 `DisabledDuplicate` 的行标灰。所以玩家看到的就是「订阅了、但那一行是灰的/没勾上」，mod 自然不加载。
  - 本机实测：`settings.save` 的 `mod_settings.mod_list` 里 `SiChar` 有**两条**（`mods_directory` 与 `steam_workshop`，均 `is_enabled=true`），日志里 `Mod with ID SiChar and version v1.2.6 is loaded both via Steam and local mods directory. Disabling the Steam workshop version.` 出现 5 次 —— 正是这个机制。
  - 给玩家的处置：只保留一份（删掉 `<游戏>/mods/SiChar/` 或取消订阅），并在 mod 列表手动勾上；若勾了仍是灰的，退出游戏后把 `%APPDATA%/SlayTheSpire2/steam/<id>/settings.save` 里 `mod_settings.mod_list` 中 `id` 为 `SiChar` 的条目删掉（游戏会按默认启用重建）。自测本地的流程也改为：只在需要验某个构建时临时拷进 `mods/SiChar`，验完立刻删掉，避免与工坊那份互顶。
- **先古之民台词实装（9 位 + 建筑师）**，v1.3.0。
  - 本地化：新建 `localization/{zhs,eng}/ancients.json`，各 **91 条键**（`<先古>.talk.SICHAR-SI_CHARACTER.<组>-<行>[r].<ancient|char>` + `.next` 按钮文字）。组结构：第 1 组 3 行（首次，VisitIndex 0）、第 2 组 1 行带 `r`（重复，VisitIndex 1）、第 3 组 3 行（二次，VisitIndex 4）；瓦库首组 2 行；**建筑师三组全部带 `r`**（0/1/2 次访问，3/2/3 行，`EndAttackers = Both`），与本体写法一致。
  - 关键：光写本地化**不会被调用** —— 每个先古之民的 `DefineDialogues()` 里 `CharacterDialogues` 字典是硬编码的 5 个原版角色，`AncientDialogueSet.GetValidDialogues(characterId)` 查不到就退到 `ANY` 通用对白，而建筑师**连 ANY 都没有**（`TheArchitect.cs:325` 还传 `allowAnyCharacterDialogues: false`）→ 不注册就一句台词都没有。新增 `Patches/SiAncientDialoguePatches.cs`：9 个 Harmony 后缀往各 `DialogueSet` 里注册 `SICHAR-SI_CHARACTER`（`DialogueSet` 属性里 `DefineDialogues()` 之后紧接着 `PopulateLocKeys()`，所以后缀注入的对话会被正常解析）。
  - 台词按官方 wiki（[Si](https://endfield.wiki.gg/wiki/Si) / [Si/Story](https://endfield.wiki.gg/wiki/Si/Story)）重写：她是岁之残魂被十二位兄姊经星门带出、注入各自一份权能而「生」的第十三个碎片，样样会、样样不精（滴墨的太阳、带洞的盾），住在无陵的画里，不承认自己是任何人的代理人。草案见 `docs/祀_先古之民台词_草案v2.md`。
  - 构建：dll `4F2D1CB9092A1C8B5F97C7AE94FF3CB0`、pck `0CCA5DBB5441D614D0E34021B116E9D0`（40,118,304 B），已装机（本地 v1.3.0 > 工坊 v1.2.6，游戏加载本地这份）。
- **文案：建筑师首组台词「十三份碎片」→「十二份碎片」**（用户指定）。`THE_ARCHITECT.talk.SICHAR-SI_CHARACTER.0-0r.ancient` 改为「十二份碎片拼出来的东西，也敢走到我面前。」，英文同步 "Twelve pieces stitched together, and you still walk up to me."。版本 v1.3.0 → **v1.3.1**；重新导出 pck（`8C38D0140987CD08606C18385827D8A8`，dll 未变 `4F2D1CB9…`），已装机。
  仍留「十三」的三处（等确认是否一并改）：`NEOW…0-0.ancient`「..十三.. 份.. 拼.. 起来.. 的.. 人...」、`NONUPEIPE…2-0.ancient`「你身上有十三根线」、`VAKUU…0-0.ancient`「十三个人挤在一具身体里」。
- **文案：其余「十三」全部改为「十二」**（用户指定）。`NEOW…0-0.ancient`「..十二.. 份.. 拼.. 起来.. 的.. 人...」、`NONUPEIPE…2-0.ancient`「你身上有十二根线」、`VAKUU…0-0.ancient`「十二个人挤在一具身体里」，英文同步（Twelve pieces / Twelve threads / Twelve souls）。全表已无「十三」。版本 v1.3.1 → **v1.3.2**，pck `C1089E5BEF09ED1809B72263372EFDFE`，已装机。
- **v1.3.2 已上传创意工坊（带更新说明）**。changeNote =「加入了先古之民和建筑师的对话」。content：`SiChar.pck` `C1089E5BEF09ED1809B72263372EFDFE`（40,118,304 B）、`SiChar.dll` `4F2D1CB9092A1C8B5F97C7AE94FF3CB0`、`SiChar.json` `v1.3.2`。简介同步两处：版本块 `Mod 版本 v1.2.6 → v1.3.2`，更新日志新增 `v1.3.2：加入先古之民与建筑师的专属对白。`（简介长度 1418 → 1449）。上传日志：`No modifications were made to dependencies.` + `Successfully uploaded … id 3833583546`，无 `Failed to set` 记录；重新查询后客户端缓存（3537 B）中检出 `v1.3.2` 与新增的更新日志行。备份 `workshop.json.bak-20261115-1917`。
- 注意：本地与工坊现在都是 `v1.3.2`，**下次改本地代码前先抬到 v1.3.3**；另外同版本并存时游戏会判 `DisabledDuplicate`（本地优先、工坊那份被禁用），只订阅工坊的玩家不受影响。
- **玩家反馈「进火堆黑屏」但本地无法复现** → 先加自证日志（v1.3.3，仅本地、未推工坊）。`ModInitializer` 启动时读取同目录 `SiChar.json` 的 `version`，打一行 `[SiChar] build vX.Y.Z loaded from <dll 绝对路径>`——玩家日志一贴就能区分「旧版本 / 本地副本 / 工坊副本」。dll `0163C1B47BBBEB58802B9C5134F465C8`。
- 排查清单（按可能性）：①玩家机器上**同时有本地 `mods/SiChar` 与工坊订阅**——日志会是 `Mod with ID SiChar and version … Disabling the Steam workshop version.`，若本地那份是 v1.2.3（带 `NRunMusicController.StopMusic` 的旧版），火堆必崩；②**God Mod（3747719229）**在 v0.113.0 上火堆必崩（`ApplyRestSiteTweaks` → `MissingMethodException: SmithRestSiteOption.set_SmithCount`，我们自己 16:28 撞过一次），玩家装了它就会复现；③玩家 Steam 未更新到 v1.3.2；④图形/驱动层黑屏（无托管异常）。
- 我们自己的火堆链路目前是全防护的：`RestSiteCharacterArtPatch` 走 `CallDeferred` + 每步 `IsInstanceValid` + 整段 try/catch；旧崩因（`StopMusic` → `UnloadActBanks`）已在 v1.2.5 删除。
- **玩家「卡住」（战斗结算不结束）定位：不是祀，是角色 mod `Cerydra`**。日志：
  ```
  [INFO] CHARACTER.CERYDRA fought ENCOUNTER.SKULKING_COLONY_ELITE for the first time and WON >:)
  [ERROR] System.ArgumentOutOfRangeException: ... (Parameter 'character')
          Actual value was CHARACTER.CERYDRA (44397912).
     at ProgressSaveManager.CheckFifteenElitesDefeatedEpoch_Patch2(...)
     at ProgressSaveManager.UpdateAfterCombatWon_Patch1(...)
     at CombatManager.EndCombatInternal(...)
  ```
  机理：本体 `ProgressSaveManager.CheckFifteenElitesDefeatedEpoch`（以及 `…Bosses…`、`ObtainCharUnlockEpoch`）是**硬编码 7 个原版角色的 if 链**，不认识的角色直接 `throw new ArgumentOutOfRangeException("character", …)`；它在 `UpdateAfterCombatWon` 里，**每打赢一场精英/Boss 都会调用**，异常打断「战斗结束」async 链 → 战斗结算卡死（不是闪退）。BaseLib 本来有 prefix：角色 `is ICustomModel` 就跳过；但 Cerydra 没走 BaseLib 基类，绕过了保护。祀 是 `PlaceholderCharacterModel : CustomCharacterModel : ICustomModel`，有保护，不触发。
  兜底：新增 `Patches/SiEpochSafetyPatch.cs`——给这三个方法各加一个 prefix，**只要角色不是本体那 7 个就跳过**（等价「该角色没有编年史解锁」）。这样玩家即使装着别人的问题角色 mod，也不会再卡死。v1.3.4，dll `AF87F6AD3C81E0CCEA24ECEC1A4660C9`（仅本地装机，未推工坊）。
  给 Cerydra 作者的建议：角色继承 BaseLib `CustomCharacterModel` / 实现 `ICustomModel`，或自行 patch 这三个方法。
- 顺带确认：本机游戏已是 **v0.113.1**（我们参考源码是 v0.113.0），本次会话 `[SiChar] patches installed: 34, none skipped` —— 34 个补丁类在 v0.113.1 上全部安装成功。
- **修复：卡面伤害/格挡数值不随力量、虚弱、易伤、本能变动**（玩家反馈：墨涌、谁都不许扫兴）。根因是把「基础值 + 每单位加值」手算成 `DynamicVars.Damage.BaseValue + n × PerX`，再用 `DamageCmd.Attack(decimal)` 打出去 —— 结算时 `CreatureCmd.Damage` 仍会走 `ModifyDamage`（所以实际伤害没错），但**卡面显示只拿得到基础值**；`{Total}` 那种自定义占位符更是永远不变。
  改为本家 `PerfectedStrike` / `AshenStrike` 的标准三件套：`CalculationBaseVar` + `ExtraDamageVar`/`CalculationExtraVar` + `CalculatedDamageVar`/`CalculatedBlockVar`（`.WithMultiplier((card, target) => …)`），卡面改用 `{CalculatedDamage:diff()}` / `{CalculatedBlock:diff()}` / `{ExtraDamage:diff()}` / `{CalculationExtra:diff()}`，结算走 `DamageCmd.Attack(DynamicVars.CalculatedDamage)` 与 `CreatureCmd.GainBlock(…, CalculatedBlock.Calculate(target), CalculatedBlock.Props, …)`。
  涉及 5 张牌（同类问题一次修完）：**墨涌**、**谁都不许扫兴**、**借势**、**最后一笔**、**机灵的伙计**（伤害+格挡）、**墨阵**、**山河为墨**（纯格挡）——实际是 7 张。倍率取数：墨涌=化物个数、借势=手牌息壤数、最后一笔=目标墨痕层数、机灵的伙计=化物层数总和、墨阵=化物个数、山河为墨=全场敌人墨痕层数。
  版本 **v1.3.6**：dll `B0C7B8455F72B43207354D094E43DFDA`、pck `1A0B97FE168E5A80F78B27A3E587A9DD`，已装机（未推工坊）。
- **v1.3.6 已静默上线创意工坊**（未写更新说明、未改简介/标题/可见性/依赖）。content：`SiChar.pck` `1A0B97FE168E5A80F78B27A3E587A9DD`、`SiChar.dll` `B0C7B8455F72B43207354D094E43DFDA`、`SiChar.json` `v1.3.6`。上传日志：`No modifications were made to dependencies.` + `Successfully uploaded … id 3833583546`，`Failed to set` 计数 0。备份 `workshop.json.bak-20261117-1942`。
  本次内容：① 7 张牌的伤害/格挡改为 Calculated 口径（随力量/敏捷/虚弱/易伤/本能实时刷新）；② 跨 mod 防卡补丁（别人家的角色 mod 在精英/Boss 结算抛 `ArgumentOutOfRangeException` 时不再卡死）；③ 启动日志 `[SiChar] build vX loaded from …`。
  简介里的「版本与依赖」仍写着 `v1.3.2`（静默更新没动简介），下次带说明更新时一起改。
- 本地与工坊现在都是 `v1.3.6`，**下次改本地代码前先抬到 v1.3.7**。
- **工坊简介加入「安装与启用」防呆流程 + 4 张流程配图**（用户提供截图）。简介新增 `[h2]安装与启用（跟着点就行）[/h2]`：① 订阅后自动拉 BaseLib，列表里没有就手动订阅 → ② 主菜单「设置」→ ③ 「模组设置」→ ④ 确认「祀 - 自定义角色」与「BaseLib」都已勾选（改完建议重启）→ ⑤ 开新局在角色选择里选祀（75/75、初始遗物「枢壤仪」）；末尾附排错指引（先查勾选，仍不行发 `%APPDATA%/SlayTheSpire2/logs/godot.log`）与「配图：展示图第 9~12 张」。简介长度 1449 → 1911。
  配图：把 4 张 2560×1530 截图转成 1280 宽、q88、4:4:4 基线 JPEG（157 KB / 107 KB / 99 KB / 276 KB），以 `09_setup_mainmenu.jpg`…`12_setup_charselect.jpg` 加入 `previews/`，上传日志确认 `Adding new preview file` ×4、无 Removed。
  第一次上传因 `k_EResultTimeout` 失败（Steam 侧超时，`Failed to set` 0），**立即重试后成功**：`Successfully uploaded … id 3833583546` + `No modifications were made to dependencies.`。changeNote 仍为 None（未生成更新说明）。简介复核（客户端缓存 4444 B）检出「安装与启用 / 模组设置 / 角色选择（选祀）」，旧内容（专属遗物、先古之民对白）都在。备份 `workshop.json.bak-guide-20261117-2328`。
- **「简介里看不到流程」→ 把「安装与启用」整块挪到简介开头**。原因：上一版把它放在 `[h2]反馈[/h2]` 之前（简介最底部，1911 字），Steam 长简介默认折叠，玩家不展开全文就看不到。现在顺序是：`[h1]标题 → 开场一段 → [h2]安装与启用 → 角色定位 → 三套体系 → …`（描述内下标 103，`角色定位` 在 565）。
  顺手把过期的版本块补上：`Mod 版本 v1.3.2 → v1.3.6`、`游戏版本 v0.113.0 → v0.113.1`（与当前线上 v1.3.6 / 本机 v0.113.1 一致）。changeNote 仍为空（静默）。上传 `Successfully uploaded … id 3833583546` + `No modifications were made to dependencies.`；再查询一次确认线上描述开头就是「安装与启用」，客户端缓存 4444 B。备份 `workshop.json.bak-move-20261117-2331`。
- **模组设置：祀的 BGM 专属开关 + 音量滑块**（玩家反馈需要单独调节），v1.3.7。用 BaseLib 的 `SimpleModConfig`：
  - 新增 `Config/SiCharConfig.cs`（命名空间 `SiChar.Config` → 配置文件 `%APPDATA%/SlayTheSpire2/mod_configs/SiChar.cfg`）：`[ConfigSection("BgmSection")] bool BgmEnabled = true`、`[ConfigSlider(0,100,5)] int BgmVolume = 100`；`ModConfigRegistry.Register("SiChar", new SiCharConfig())` 在 `ModInitializer` 里调用。
  - 入口：设置 → **模组配置 (BaseLib)** → 左栏「祀」→「祀 · 音乐」分组，里面有「播放专属 BGM」勾选框和「BGM 音量（%）」滑块（0-100，步进 5，默认 100）。
  - 接线：`SiMusicController.TargetGain()` 改为 `游戏音乐音量 × VolumeFactor`（`VolumeFactor = 开关 ? 音量% × 0.3 : 0`）；`Play` 在关闭时直接跳过并收掉当前曲；`TickDuck`（每 200ms）在关闭时 `Stop()` 并把原版 BGM 音量还回去，开启时若淡变已结束则把当前曲对齐到新目标增益 —— **拖滑块实时生效，不用重开战斗**。
  - 本地化：新增 `localization/{zhs,eng}/settings_ui.json`（4 条：`SICHAR.mod_title` / `SICHAR-BGM_SECTION.title` / `SICHAR-BGM_ENABLED.title` / `SICHAR-BGM_VOLUME.title`）。Key 规则来自 BaseLib：`settings_ui` 表、`<PREFIX><SLUG(属性名)>.title`，前缀是根命名空间大写 + `-`。
  - 已知行为：战斗中**关掉**开关会立刻停曲；**重新打开**要等下一场战斗才补播（当前战斗不中途起播）。
  - 构建：dll `DDE363913E722520DA4981C26113B162`、pck `60A58F5F802EED81DA612E7727891565`，已装机（本地 v1.3.7 > 工坊 v1.3.6）。
- **v1.3.7 已上架创意工坊（带更新说明）**。changeNote：「新增模组设置：设置 → 模组配置 (BaseLib) → 祀，可单独开关祀的 BGM 与调节音量。」简介同步：版本块 `v1.3.6 → v1.3.7`、更新日志新增 `v1.3.7` 一行（1982 字）。content：`SiChar.pck` `60A58F5F802EED81DA612E7727891565`、`SiChar.dll` `DDE363913E722520DA4981C26113B162`、`SiChar.json` `v1.3.7`。上传：`Successfully uploaded … id 3833583546` + `No modifications were made to dependencies.`，`Failed to set` 0。查询复核（缓存 4579 B）检出 `v1.3.7`、`新增模组设置`、更新日志新行，旧内容（安装与启用 / 专属遗物 / 先古对白）都在。备份 `workshop.json.bak-20261120-0116`。
- 本地与工坊现在都是 `v1.3.7`，**下次改本地代码前先抬到 v1.3.8**。
- **「起笔不算攻击牌」修复**：`SiFirstStroke`（起笔）与 `SiInkBreak`（破墨）虽然 `CardType.Attack`，但结算用的是 `CreatureCmd.Damage(...)` —— 那只是「直接扣血」，不走 `DamageCmd.Attack` 的 `AttackCommand`，因此 **`Hook.AfterAttack` 一类「攻击」钩子不会触发**（受击反弹/化物计数/剑击出手等按「发生了一次攻击」判断的效果都看不到它），也没有出手特效。两牌改为 `DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(...).WithHitFx("vfx/vfx_attack_slash").Execute(...)`。
  顺带修了 `SICHAR-SI_INK_BREAK.selectionScreenPrompt`：原来引用了不存在的占位符 `{InkMarkBonus:diff()}`（CanonicalVars 里没有这个变量，选牌界面会显示异常），改成与卡面一致的「造成{Damage:diff()}点伤害。若目标拥有[gold]墨痕[/gold]，此牌费用变为0。」中英同步。
  其余用 `CreatureCmd.Damage` 的两处**保持原样**：`SiSweepBrush`（刻意 `ValueProp.Unpowered`，避免被墨痕的 ModifyDamageAdditive 吃掉层数，代码里有注释说明）、`SiLooseSoil` 的弃牌加伤（主伤害本来就走 AttackCommand）。
  版本 **v1.3.8**：dll `4DFA4B8747996D3D3EE114B1E8FFC2EB`（bin/Debug，276,480 B）、pck `944D01EFDD75589BDA2388C88000A0C3`。**注意**：构建时游戏正在运行（SlayTheSpire2.exe 38956）占着 `mods/SiChar/SiChar.dll`，pck/json 已替换、dll 还是 v1.3.7 的旧文件，需关掉游戏后再拷一次 dll。
- **临时测试手段（可回滚）**：日志显示游戏只加载工坊副本（`mods/SiChar` 那份被 `Skipping loading mod SiChar, it is set to disabled in settings` 跳过），所以把新 dll + manifest 直接覆盖进 `D:/steam/steamapps/workshop/content/2868840/3833583546/`（原文件备份 `SiChar.dll.bak-20261113-0222` / `SiChar.json.bak-20261113-0222`，pck 未动，仍 `ECB7562D…`）。正式上传时这三件会被 `ModUploader` 覆盖，无需手动还原。

---

## 2026-11-11

### 修正
- **环绕武器不转（只出现在原地）**：第一版写成 `Node2D` 子类并重写 `_Process`，但本工程是 `Microsoft.NET.Sdk` + 裸 `GodotSharp.dll` 引用（不是 `Godot.NET.Sdk`），**不跑 Godot 源生成器**，子类没有引擎方法表，`_Process`/`_Ready` 一次都不会被引擎调用；日志里只有 `orbit attached`、之后全无输出，剑就停在挂载时那次 snap 的位置。改法：`SiWeaponOrbit` 降级成静态类，只创建原生 `Node2D`/`Sprite2D`（不走子类虚方法），由 `NRun._Process` 的 Harmony 后缀每帧调 `TickAll` 推进；另挂 `NTargetManager._Process` 作为战斗内的第二驱动点（防止树暂停时 NRun 停摆），`TickAll` 用 `Engine.GetProcessFrames()` 去重保证一帧只推进一次。顺带加 `[SiChar][WEAPON] tick driver alive` 一次性日志，下次能直接确认驱动是否在跑。
- **部分攻击牌不触发剑击动画（如 0 费的起笔）**：`SiFirstStroke` 这类牌不走 `AttackCommand`，直接在 `OnPlay` 里调 `CreatureCmd.Damage`，而角色攻击动作只在 `AttackCommand.Execute` 里由 `CreatureCmd.TriggerAnim` 触发 → 剑完全不动。改法：新增 `SiWeaponDamageStrikePatch`，只挂 `CreatureCmd.Damage` 最底层那个重载（`IEnumerable<Creature>` + `decimal` + `ValueProp` + `Creature?` + `CardModel?` + `CardPlay?`，其余 9 个重载都汇入它），当 `cardPlay != null` 且 `card.Type == Attack` 且伤害目标是敌方时补一次剑击；补之前用 110ms 窗口避开 `AttackCommand` 已经触发过的那一次（`TriggerAnim` 只等 `min(0.15*0.5, 0.25)=0.075s` 就落地伤害，75ms < 110ms 所以不会双重出手）。
- **创意工坊条目简介被自己的上传覆盖（事故）**：`ModUploader upload` 会一次性提交 `workshop.json` 的 `title` / `description` / `visibility` / `changeNote` / `tags` / `dependencies`，不只是变更说明。工作区里的 `description` 一直是 11-04 建工作区时的**短简介**，而页面上由用户手动贴的 BBCode 长简介从未回写进该文件 → 本次上传把长简介覆盖成短版。补救：把重写的中文长简介（847 字，含三体系 / 内容量 / 依赖 / v1.2.0 更新日志 / 反馈渠道）写回 `workshop.json` 并再次上传（内容未变、Steam 无增量）；同时把 `changeNote` 与 `tags` 置 `null`，让本次上传只改简介、不重复写变更说明、不动标签（README 原文：属性可置 `null` 表示保持不变）。教训：**上传前必须核对 `description`，且只改要改的字段，其余置 `null`**；`workshop.json` 每次上传前备份（`workshop.json.bak-<时间>`），`changeNote` 原文另存 `changeNote-<版本>.txt`。

### 数值
- **环绕武器放大 + 改水平圆环轨道**：剑长 = 角色显示高度 × 0.52 → **0.66**（187px → 238px）；轨道从扁椭圆（宽×0.45 / 高×0.13）改为水平圆环投影（水平半径 = 宽 × **0.85**、垂直半径 = 水平半径 × **0.34**，即 217×74px，绕身范围接近角色宽度的两倍）；中心上抬 6% → **10%**；上下起伏 ±3px → **±4px**；突进停距 46px → **58px**、斩过距离 22px → **30px**（配合更大的剑）。新增四个手感参数：绕行速度呼吸 SpeedBreath = 0.28（时快时慢，像被甩着走）、投影角速度非均匀 AngleSkew = 0.22（两端快、正前后慢）、轻抖 Jitter = 0.035（半径 3.5% + 高度 2.4px 二次呼吸，避免机械臂感）、纵深缩放 DepthScale = 0.10（转到近处放大 1.05、转到身后缩小 0.95 并压暗到 0.85）。
- **再次放大**：剑长 0.66 → **0.80**（238px → 288px，比角色宽度还长）；轨道水平半径 0.85 → **1.05**（217px → 268px，圆环直径约角色宽度的 2.1 倍）；突进停距 58 → **68px**、斩过 30 → **36px**。按用户反馈「剑再大一些，环绕半径也再大一些」。
- **环绕速度减半**：一圈 **4.2s → 8.4s**（按用户「环绕速度放慢到一半」）。剑长/半径/起伏等其余参数不变。
- **格挡位定稿**：格挡位 = 胸口朝攻击方偏出角色宽度的 **0.22**、剑身从竖直往攻击方压 **0.42 rad**（斜竖挡在身前），剑在挡位停留 0.30s 后归轨。
- **格挡失败：先挡着 → 顿一下 → 斜甩到另一侧**：`BeginKnock` 不再立刻弹，而是先在挡位停 `FailHold = 0.34s → 0.18s → 0.10s`（期间照常显示挡格姿势、不出火花），到点才崩开；崩开方向从「朝外顶」改为**穿过身体甩到另一侧**（`KnockCrossRatio` 1.05 → **1.45** 个角色宽度，右敌人往左飞、左敌人往右飞），同时上飘 0.13 → **0.20**、上拱弧线 9 → **14px**、飞行 0.26 → **0.30s**，甩得更远更明显，剑身转 `KnockSpin = 1.0 rad` 形成斜飞姿态，飞行时长 0.30 → **0.26s**。这样「挡住」和「没挡住」的差别是「有没有被甩开」，而不是「剑飞了多远」。
- 旧记录（第三版的过程留档）：**弹开改为「弹簧回弹 + 高频震颤」**：前两版把剑推得越来越远（0.52 → 0.82 → 1.15 个角色宽度），用户反馈「只像飞出去，而不是被弹开」。第三版反过来压短位移、加撞击感：推开 **1.15 → 0.46 个角色宽度**、上飘 **0.30 → 0.13 个高度**、甩转 **2.0 → 0.55 rad**（幅度太大就读成「剑被甩出去」，压小之后剑身仍保持挡位的竖直朝向、只是被顶开）、上拱弧线 26 → **9px**；新增 `KnockBurst = 0.055s`（崩开只用 0.055s 冲到最远，之后按 `1 - 0.12·sin(πv)` **弹回 12% 再稳住**，弹簧式回弹）、`KnockVibrate = 9px`（撞击后按 `sin(u·95)` / `cos(u·113)` 高频震颤、两次方衰减，剑身另叠 `sin(u·121)` ±0.10 rad 抖动）；剑身 `Modulate` 在 0.14s 内红闪（G/B 各压 38%/44%）后恢复。
- **格挡时间长一倍**：`GuardHold` **0.30s → 0.60s**（用户「适当延长格挡时间」，挡住时姿势要留得住）。
- **格挡位朝攻击方一侧偏出**：`GuardSideRatio` **0.22 → 0.52** 个角色宽度，倾角 `-π/2 + 0.42 × side`——剑站到身体轮廓之外（敌人打上来的那一侧），敌方的攻击特效压不住它；左右敌人按攻击方位置镜像（第一版曾固定偏右，左侧敌人就不对了，已修）。
- **破盾火花改红色并放大**：`ShowSpark` 由暖黄 `Color(1f, 0.90f, 0.72f)` × 1.8 改为 **红色 `Color(1f, 0.18f, 0.14f)` × 3.1**（放大后再 ×1.5 到 3.1），存活 **0.24 → 0.34s**；且改为在**崩开瞬间**（顿帧末）释放，不再是顿帧开始就亮。
- **被甩飞时剑身明显偏红**：红闪时长 **0.14 → 0.30s**（覆盖整个飞行段），G/B 通道各压 **38%/44% → 62%/70%**，飞出去的那一秒剑是暗红色的。

### 新增
- **角色战斗逐帧动画接线（idle / hurt / attack / cast / die）**：祀的角色视觉本来就是逐帧图（`art/idle/` 96 张 webp + `AnimatedSprite2D`），但 `si_idle_frames.tres` 里除 `idle` 外的 `attack`/`hit`/`cast`/`dead` 只是**占用 idle 前 12 帧的占位**，且没有任何代码切换——战斗中受击和死亡都在循环 idle。现改为：资源重建为 `art/si_frames.tres`（5 条动画），新增状态机 `ModSiChar/Visuals/SiSpriteAnim.cs` 按引擎 trigger 播放对应动画（`Hit→hurt`、`Attack→attack`、`Cast|PowerUp→cast`、`Dead→die`、`Idle/Revive→idle`），一次性动画播完自动回 `idle`，`die` 停在末帧。
- **两条 Harmony 挂点** `ModSiChar/Patches/SiCreatureAnimPatch.cs`：`NCreature.SetAnimationTrigger` 后缀（受击/攻击/施法的正规入口）；`NCreature.StartDeathAnim` 后缀（`StartDeathAnim` 里只有当 `_spineAnimator != null` 时才发 `"Dead"`，自定义视觉永远收不到，必须单独补）。两者都只对 `Character is SiCharacter` 生效，原版角色不动。
- **三个工具脚本**：`tools/make_frames_tres.py`（按 `art/<anim>/` 目录重建 SpriteFrames 资源）、`tools/anim_ingest.py`（任意分辨率帧序列 → 裁 alpha 包围盒 → 缩到 283×400 画布 → 写 webp，`--batch` 支持一次导入多条）、`tools/anim_standin.py`（从 idle 首帧派生一套临时替代动画）。
- **战斗中武器环绕祀飞行「玉中身」**：`ModSiChar/Visuals/SiWeaponOrbit.cs`（静态类 + 原生 `Node2D`/`Sprite2D`，椭圆参数轨道、解析求切线、每帧 lerp 跟随、按半圈切换人物前后层级并压暗），挂点 `ModSiChar/Patches/SiWeaponOrbitPatch.cs`（`NCreature._Ready` 后缀，仅 `Character is SiCharacter` 时挂一把）。贴图 `SiChar/art/weapon/si_weapon.png`（1806×373 带透明通道，剑尖朝 +x）。参数：一圈 4.2s、剑长 = 角色显示高度 × 0.52、轨道半径 = 宽 × 0.45 / 高 × 0.13、中心上抬 6%、上下起伏 ±3px、身后透明度 0.85。参照本家 `NSovereignBladeVfx`（储君飞剑）的轨道 + 层级切换思路，但不走 Spine、不建 Path2D。
- **受击格挡 / 破盾弹开（剑的防御反应）**：剑平时绕身，受到**敌方**伤害时按 `DamageResult` 分流——`UnblockedDamage == 0`（完全挡住、没掉血）→ 剑横斜竖挡在角色身前，伴随一次白色火花与短促顶剑抖动，保持 0.30s 后回轨道；`UnblockedDamage > 0`（破盾掉血）→ 若已在挡位就直接从挡位被弹开（否则先用 0.055s 快速补一个挡姿再弹），推开 + 上飘 + 剑身甩转 0.16s，悬停 0.14s 后回轨道。时序常量：`GuardIn 0.10 / GuardHold 0.30 / KnockIn 0.16 / KnockHold 0.14`，单帧步长仍受 `MaxDelta 0.05` 限制，所以短时间常量实际按帧粒度取整。
  挂点：新增 `SiWeaponGuardPatch`，挂引擎静态事件 `Hook.AfterDamageReceived`（`Hook.cs:429`，由 `CreatureCmd.cs:415` 在伤害结算完、格挡判定之后调用，`DamageResult.BlockedDamage/UnblockedDamage` 都在），只对 `Character is SiCharacter` 且伤害来自敌方（`dealer != null && dealer.Side != target.Side`）生效；剑正在出手（`Mode.Attack`）时不打断。
  特效资源：新增 `SiChar/art/weapon/si_guard_spark.png`（192×192，程序生成的径向光晕 + 8 道射线，`tools_tmp/_spark.py`），格挡瞬间以角色宽 ×0.42 的基准尺寸放大淡出 0.24s。
- **用剑代替角色出手（攻击动画）**：攻击不再播角色自己的 `attack` 帧，改为剑离轨冲刺斩。时序按引擎真实节奏排：`AttackCommand.Execute` 每段伤害前调 `CreatureCmd.TriggerAnim`（`AttackCommand.cs:584`，`_playOnEveryHit` 默认 true，3 连击就触发 3 次），`CreatureCmd.cs:996` 只等 `min(waitTime*0.5, 0.25)` 就落地伤害，祀的 `AttackAnimDelay = 0.15f`，所以排成「突进 0.075s + 横斩 0.085s = 0.16s」，刀刃扫过目标的瞬间正好是伤害跳字。参数：停在目标前 46px、斩过目标 22px、收势 0.12s 无新触发就回轨（0.22s）、连续 6 段后改成贴脸连斩（退距减半）、残影 3 层（取 2/4/6 帧前的位置，alpha 0.40/0.20/0.13）。目标捕获：新增 `SiWeaponAttackNotePatch`（`AttackCommand.Execute` 前缀）反射读私有的 `GetPossibleTargets()`（纯函数、不碰 `Rng`、不影响联机同步）记到静态 `_pending`，`NCreature.SetAnimationTrigger("Attack")` 时取用；多目标时按段数轮换目标，形成横扫。

### 变更
- **Spine 绑骨路线正式搁置**：立绘细节量太大，绑骨不是短期能完成的工作；改走「AI 序列帧 + 逐帧动画」——这条管线在项目里本来就跑通了（96 帧 idle），扩展成本远低于绑骨。
- **角色攻击帧改为不播放**：`SiCreatureTriggerPatch` 里 `Attack` 先走 `SiWeaponOrbit.TryStrike`，成功就 return、不再调 `SiSpriteAnim.Play`；只有没挂上剑（缺贴图/缺视觉节点）时才回退到角色 `attack` 帧。以前做的 attack 临时帧先留着当兜底。
- 场景 `scenes/si_character_sprite.tscn` 的 `SpriteFrames` 引用从 `res://SiChar/art/si_idle_frames.tres` 改为 `res://SiChar/art/si_frames.tres`，旧文件删除（全仓库只有这一处引用）。
- 当前 `hurt`(5 帧) / `attack`(6 帧) / `cast`(6 帧) / `die`(10 帧) 是**程序化临时替代**（红闪+后仰、前冲、上浮冷光、去色倾倒淡出），只为验证接线；等真序列帧进来后用 `tools/anim_ingest.py` 一条命令替换。

### 工程
- 编译 0 错误（39 条既有警告 CS8632/CS8600 等）；dll `fefce50a4cbb4035df9adf28faec31c2`（227328 B）。
- pck `2610678e20a0db3859c45485bf014153`（39089496 B），已装机到 `D:/steam/steamapps/common/Slay the Spire 2/mods/SiChar/`，备份 `SiChar.pck.bak-20261111-0408`。
- 资源自检：headless 载入 `si_frames.tres` 得到 `["attack","cast","die","hurt","idle"]`，场景可实例化，`Visuals/Sprite` 默认播放 `idle`。
- 踩坑：`SpriteFrames.GetAnimationSpeed` 在 Godot C# 里返回 `double`，写成 `float` 会 CS0266；`IsInstanceValid` 是 `GodotObject` 的静态方法。
- 武器环绕版：编译 0 错误（48 条既有警告）；dll `fd3c97a979673925d9505258c76cea77`（230912 B）、pck `bfaa8af1b95f8c16bdf17ee9ebc87994`（39476420 B），已装机，备份 `SiChar.pck.bak-20261111-0500`，pck 内已确认含 `res://SiChar/art/weapon/si_weapon.png`。
- 修正后 dll `2e1b90d567ba5f2b3f47a70652c9a112`（232448 B），pck 未变（贴图已在包内），已装机（csproj 的 PostBuild 目标自动拷贝，游戏未运行时生效）。三个补丁类都加了 `Prepare()`，用 `AccessTools.Method(...) != null` 守卫，方法名对不上时整体跳过而不是让 `PatchAll` 抛异常把其它补丁一起带停。
- 教训登记：**mod 工程里的 Godot 节点不要靠 `_Process`/`_Ready`/`_Input` 等虚方法**，一律用 Harmony 挂引擎侧已有的每帧方法；只有 `Godot.NET.Sdk` 工程才有源生成器。
- 剑击版 dll `d98fe936ce1683c07e835b99c15fb8ea`（238080 B），编译 0 错误；首次装机时游戏仍在跑（PID 21328）锁住 dll，关游戏后手动覆盖，源与装机副本 md5 一致。pck 未变（`bfaa8af1b95f8c16bdf17ee9ebc87994`，剑击只用已有贴图，无新资源）。
- 离线预览：`tools_tmp/_attack_preview.py` 用与 C# 相同的常量仿真时序，输出 `素材库/祀/武器/剑击预览.png`（9 帧接触印相）与 `剑击预览.gif`（30fps 0.6s）。
- 环绕放大 / 圆环轨道 / 起笔补丁版：编译 0 错误，dll `43daed7eb9979156de6fdb340748fed3`（241152 B），已装机（源与装机副本 md5 一致）；pck 未变（`bfaa8af1b95f8c16bdf17ee9ebc87994`，仍无新资源）。
- 预览脚本同步：`tools_tmp/_orbit_preview3.py`（8 相位圆环预览，2400×1320）、`tools_tmp/_attack_preview.py` 常量更新为 0.66 / 0.85 / 0.34 / 58 / 30，重出 `武器环绕预览.png` 与 `剑击预览.png|gif`。
- 再放大版：编译 0 错误，dll `59340920ce1625194e97fc038bd8b999`（241152 B），已装机；pck 未变。预览脚本按新常量重出 `武器环绕预览.png`（3920×1600）与 `剑击预览.png|gif`（`tools_tmp/_attack_preview.py` 已整份重写为 v3，含残影合成）。
- 踩坑：用 PowerShell 的 `Get-Content -replace | Set-Content` 改含中文路径的 python 脚本时，路径会被按 GBK 读再写回，产生乱码（`鏉€鎴皷濉?`）并可能破坏三引号字符串——只能整份重写。
- 受击格挡版：编译 0 错误；新增贴图经 `--import`（`reimport | si_guard_spark.png`）后 `--export-pack`，pck `ECB7562D05F9AB2C373EB774388012E0`（39,486,984 B）、dll `E1889E9923D9435AF6C3565C4870A9D9`（246,784 B）。随后把弹开距离调大（0.82 / 0.20 / 1.28）再编译，dll `2F1ED293F59364452823C86C1BEB8A05`（246,784 B），pck 不变。
- 装机：pck/dll 均已覆盖到 `D:/steam/steamapps/common/Slay the Spire 2/mods/SiChar/`，源与装机副本 md5 一致（游戏当时未运行）。
- 弹开加强版（v2）：`AdvanceKnock` 重写为「顿帧 → 弧线弹飞 → 回摆」三段，`ShowSpark` 增加 `power`/`tint` 参数；编译 0 错误（仅既有 CS8632/CS8600 警告），dll `EA90DAD15FC6F1FAB5E05DD53858E531`（247,296 B），pck 未变（`ECB7562D…`，无新资源）。已装机，源与装机副本 md5 一致（游戏未运行）。
- 弹开第三版（弹簧回弹）：`AdvanceKnock` 改为「顿帧 → 0.055s 崩开 → 弹回 12% → 高频震颤 → 悬停」；格挡位改固定偏右、格挡时间加倍；破盾火花改红色。编译 0 错误，dll `4F982B79BC896A38F3DA84FC9AC8A1E2`（247,808 B），pck 未变。已装机并校验 md5 一致（游戏未运行）。火花改为在顿帧结束（真正崩开）那一帧才生成；格挡位改按攻击方镜像、失败先停 0.34s 再斜甩到另一侧。踩坑：Godot C# 的 `Mathf` 没有 `Clamp01`，要用 `Mathf.Clamp(v, 0f, 1f)`（CS0117）。**本次覆盖 pck 前没有另存旧包**（上一版 `bfaa8af1…` 已被覆盖），最近的可用备份仍是 `SiChar.pck.bak-20261111-0500`（39,089,496 B，无武器贴图）。
- 离线预览：`tools_tmp/_guard_preview.py`（与 C# 同常量合成 6 帧：轨道 / 赶来挡 / 挡住+火花 / 保持 / 破盾弹开 / 弹到最远），输出 `素材库/祀/武器/受击格挡预览.png`（1260×920）。
- **编辑事故（需要知道）**：本次更新本文件时误把「读到的前 60 行」当成全文写回，11-08 之后的旧条目被覆盖丢失（仓库无 git、无备份）。下方 11-08 以前的内容已按会话记录、备份文件与工坊变更说明回溯重建，md5/尺寸只保留有据可查的部分，细节可能比原稿简略。此后改本文件一律整份读入再写回。
- 版本号 `v1.1.0` → `v1.2.0`（源 `mods_src/ModSiChar/SiChar.json` 与装机副本同步）：本地版本必须高于工坊副本，否则日志会报 `Steam version is greater than local version` 并禁用本地版。工坊条目当时尚未推送。
- **v1.2.0 已发布到创意工坊**（条目 3833583546，public）。content 三件：`SiChar.pck` `ECB7562D05F9AB2C373EB774388012E0`（39,486,984 B）、`SiChar.dll` `4F982B79BC896A38F3DA84FC9AC8A1E2`（247,808 B）、`SiChar.json` `v1.2.0`。上传日志：内容增量 9,457,153 B，`No modifications were made to dependencies.`，`Successfully uploaded ... id 3833583546`。changeNote 由用户定稿（首条改为【新增动画】），350 字。本轮未改展示图（黑块问题仍未定论）。

---

## 2026-11-08

### 修正
- **伏龙破体不溅射（宿主提前死亡时）**：`SiDragonPower.Burst` 原来用 `Owner.CombatState?.HittableEnemies` 取目标，而 `HittableEnemies` 内部会调用 `Hook.ShouldAllowHitting`；破体发生在 `Hook.AfterDeath` 的钩子派发途中，嵌套钩子查询会把候选列表判空，溅射循环一次都不执行，且异常分支没触发所以日志里什么都没有。改为 `ICombatState? state = CombatState ?? Owner.CombatState`，目标改取 `state.Enemies.Where(e => e != Owner && !e.IsDead)`，绕开钩子查询；入口补一行 `[SiChar][Dragon] burst amount=... splash=... others=...` 诊断日志，下次复现能直接看出是没进 Burst 还是列表为空。
- 同批带出 11-07 的墨痕修复（查询钩子纯函数化），本 dll 起一并生效。

### 变更
- **净水节点允许选中息壤**：`SiCleanseNode.cs:56` 的选牌过滤器去掉 `c is not SiXirang`，只保留 `c.IsTransformable`。原意是「避免白吃一次转换」，但玩家确实会想重铸牌堆里的息壤（换实例、清附魔/减费），是否浪费交给玩家判断。

### 工程
- 编译 0 错误；dll `0f49d5d0f76b35174bb5d1f479fa2535`（224256 B，含墨痕纯函数化 + 伏龙溅射 + 净水节点过滤器三处改动）。
- 安装被运行中的 `SlayTheSpire2.exe`（PID 17808）占用，待关闭后覆盖；备份名预定 `SiChar.dll.bak-20261108-1730`。
---

## 2026-11-07

### 修正
- **墨痕导致联机 StateDivergence**：`SiInkMarkPower.ModifyDamageAdditive` 是查询钩子，卡牌预览也会调用，且原实现顺手写 `_grantedPlay` / `_grantedCard` / `_landed` / `_consumed` 四个字段——预览只在本地跑，远端校验时状态对不上，日志 `Context: finished action execution PlayCardAction card: CARD.SICHAR-SI_STRATA ... Local: 3749008332. Remote: 2484895685.` 后 `[RunLobby] Disconnected. Reason: StateDivergence`。改法照本家 `VigorPower.cs:30-87`：`BeforeAttack(AttackCommand)` 时开锁（记 `_latchedCard`、`_consumed=false`），`ModifyDamageAdditive` 变成纯函数只读，`AfterDamageGiven` 落地时才置 `_consumed` 并扣层，`AfterCardPlayed` 清锁兜底。重写后 195 行。
- **创意工坊展示图全黑（未定论）**：条目页主播放器与缩略条全黑、右栏 `image.png` 正常。本地 8 张 previews 复查正常（基线 JPEG、4:4:4、单张 224~346 KB、亮度均值 41~164、无全黑帧），仍按「Steam 不吃渐进式」的假设重存并改名 `_v2` / `_v3` 强制重收图（日志 `Adding new preview file: …` ×8 + `Removing preview file: …` ×8），问题依旧。沙箱到 `steamcommunity.com` / `images.steamusercontent.com` 无路由（`curl` 返回 000），无法自验。待确认：在 Steam 客户端打开**别的**工坊条目看展示图——都黑则是客户端/CDN 拉不到图，只有祀黑则是图片本身问题。

### 变更
- 展示图统一缩到长边 1280、q88、4:4:4 基线，命名 `_v3`（旧 `_v2` 备份在 `tools_tmp/previews_v2_bak/`）。

---

## 2026-11-06

### 修正
- **本地版被创意工坊副本顶掉**：日志 `Mod with ID SiChar is loaded both via Steam and local mods directory. Steam version (v1.0.0) is greater than local version (v0.1.0), so we are disabling the local version.` → 实际加载的是 `D:/steam/steamapps/workshop/content/2868840/3833583546/` 里的旧 dll/pck，往 `mods/SiChar/` 装机全部无效。改法：本地 manifest 版本 `v0.1.0` → `v1.1.0`（源 `mods_src/ModSiChar/SiChar.json` 与装机副本同步），description 同步为「84 张卡池（息壤/墨痕/化物）+ 遗物池 + 独立能量表盘与战斗形象 + 专属 BGM 与战斗结算语音」。**此后每次改动都要保证本地版本号高于工坊条目。**

### 数值
- **战斗结算语音响度**：6 段人声 mp3 经 `ffmpeg loudnorm` 归一后替换（原文件偏小，用户反馈「音量有点小」）。

### 新增
- **每场战斗的胜利 / 战败语音**：`ModSiChar/Audio/SiEndSound.cs`（从 `res://SiChar/sfx/victory_01..04.mp3`、`defeat_01..02.mp3` 里随机抽一段，`ModAudio.PlaySound` 播放，缺资源/无 host 只 `Log.Warn` 静默降级；用 `System.Random` 而不是局内 `Rng`，避免扰动种子）。
- 挂点 `ModSiChar/Patches/SiEndSoundPatch.cs`：`Hook.AfterCombatVictory` 后缀播胜利、`CombatManager.HandlePlayerDeath` 后缀播战败，都限定 `Character is SiCharacter`。早期版本挂 `NGameOverScreen._Ready`，最终 Boss 会连响两次，已移除。

### 文案
- **一笔勾销**：描述改为显示当前总伤害 + 「本场战斗内每失去 1 点生命，此牌基础伤害永久增加 {Increase}」（升级 1 → 2）。实现未变（`CombatHpLost()` 读 `CurrentMapPointHistoryEntry.DamageTaken`，只算 `UnblockedDamage`，换节点归零）。

### 变更
- 工坊条目 3833583546 由 private 改为 **public**，changeNote 合并 11-05 / 11-06 两次改动。

### 工程
- pck `be014307ea33d2f3f61c9247e7886ddb`（37,074,300 B）、dll `5c9bd9f1601be1363c1dbfca74e294bb`（223,744 B），已装机，备份 `SiChar.pck.bak-20261106-1324`。
- 工坊推送 v1.1.0：content 换新（pck `467af9b0e04ed5adee5c3f712e7a8598`，37,061,340 B + 同版 dll），增量 4.78 MB，日志 `Successfully uploaded ... id 3833583546`。

---

## 2026-11-05

### 文案
- **一笔勾销（初版改写）**：`SICHAR-SI_STROKE_OUT.description` 去掉「每失去 2 点生命」的错误表述，改为「造成{Damage:diff()}点伤害。\n当这张牌被打出时，本场战斗内每失去1点生命，此牌的基础伤害永久增加{Increase:diff()}。」（用户选择保持「每 1 点」的实现、只改文案，卡面第一句改为显示当前总伤害）。

### 工程
- pck `2f0fbcc5697c6ba81674955c99bb1c4f`（36,483,788 B），dll 未变 `521e8762c788e8c2dbbb7040b5d04dbf`；备份 `SiChar.pck.bak-20261105-1137`。

---

## 2026-11-04

### 修正
- **横剑走笔**：描述写「每层触发一次」，实现却只出一次伤害。改为按 `SiInkMarkPower` 层数逐次 `CreatureCmd.Damage`（`ValueProp.Move | ValueProp.Unpowered`，避开墨痕自身的加伤钩子以免扣层），单次伤害 = `DynamicVars.Damage.BaseValue + SiInkMarkPower.GrindBonus()`（墨魅加伤手动补）。
- **山河共影**：施放者阵亡时记录量直接丢失。补 `AfterDeath` 覆写，把 `_recorded` / `Ratio` / 回合计数转到下一个存活敌人身上（`PowerCmd.Apply` 单目标重载返回 `Task<T?>`）。
- **谁都不许扫兴**：卡面显示的伤害不随消耗堆增长。补 `AddExtraArgsToDescription` 注入 `{Total}`，`TotalDamage()` 读 `PileType.Exhaust` 卡数，越界退回基础伤害值。

### 文案
- **墨壤可以当燃料**：卡面补「可作为燃料，代替[gold]息壤[/gold]被消耗」；墨池能力描述末尾补「（墨壤可代替息壤作为燃料）」。依据 `SiFuel.IsFuel` 同时认 `SiXirang` 与 `SiInkSoil`。

### 工程
- pck `7302563cbd67508134ae1b0e6402602e`（36,483,564 B）、dll `521e8762c788e8c2dbbb7040b5d04dbf`（221,696 B），已装机，备份 `SiChar.pck.bak-20261104-2138`；dll 覆盖时游戏仍在跑（`Device or resource busy`），两侧 md5 一致故未强覆盖。
- **创意工坊首次上传**：条目 `3833583546`「祀 · 终末地联动角色｜84 张卡 · 息壤/墨痕/化物」，visibility `private`，依赖 BaseLib `3737335127`（v3.4.7）。踩坑：`workshop.json` 的 `dependencies` 必须是数字 ID 数组（写字符串会报 `Exception thrown while parsing the workshop config!`）；`content/` 只放 `SiChar.json` + `SiChar.dll` + `SiChar.pck`，不要把游戏 `mods/SiChar` 整个目录（含上百个 .bak）塞进去。
- 卡数口径统一为 **84**（= `Pools/SiCardPool.cs` 的 `GenerateAllCards()` 条目数，此前 manifest 写 63 / 79 都不对）。

---

## 2026-10-29 ~ 2026-11-03（回溯整理）

- **卡池搭建**：84 张卡 + 独立遗物池 + 专属能量表盘 / 战斗形象 / BGM；三体系定型——息壤（0 费 Token，Retain + Exhaust，兼作燃料）、墨痕（可叠加负面，攻击消耗 1 层额外 +4）、化物（能力牌带成长，按阶位上场）。
- **六张普通牌**（夯土 / 千层 / 扬尘 / 引渠 / 浮土 / 淘洗）：按「普通池禁 Power、1 费单体 8 伤」的本家基线设计，后按「不重复、带创造性」重画；其中引渠、淘洗因与「息壤自带 Retain」冲突被替换。
- **十张新卡**（回响 / 替身 / 缘缘庄 / 山河共影 / 代理人的眷顾 / 谁都不许扫兴 / 斗转星移 / 山河为墨 / 横剑走笔 + 封印改 Attack + 三张 Token：手不停 / 大嗓门 / 跑得快）。
- **巨兽之力**重写：各化物单独计算，在场直接叠层，不在场按其自身阶位新建。
- **一笔勾销**改成巨镰式：`[SavedProperty] CurrentDamage/IncreasedDamage`、`OnPlay` 先出伤再按本场失血成长、升级只加 `Increase`。
- **卡牌库「稀有 + 攻击」整页空白**：`CanonicalModelException: Canonical model of type SiChar.Cards.SiStrokeOut used in incorrect place.`——`AddExtraArgsToDescription` 里读了 canonical 模型的 `Owner` 而抛异常；把读 `Owner` 也包进 `try` 才修好。同类隐患 `SiQuell` 一并处理。
- **战斗逐帧动画**：`art/idle` 96 帧 webp + `art/frames.tres` + `SiSpriteAnim` 状态机 + `SiCreatureAnimPatch`（受击 / 攻击 / 施法 / 死亡）。
- **Spine 绑骨路线搁置**：立绘细节量过大，改走逐帧动画；`tools/spine_anim.py`、`tools/spine_render.py`、`tools/spine_run.py` 与示例输出留在 `spine/` 供参考。

---

## 记录模板

```
## YYYY-MM-DD

### 修正
- **一句话标题**：现象 → 根因（带文件:行号）→ 改法。

### 数值
- **卡名 / 机制名**：旧值 → 新值（理由）。

### 文案
- **卡名**：旧文案 → 新文案。

### 新增
- 新卡 / 新能力 / 新资源 / 新工具：路径 + 作用 + 关键参数。

### 变更
- 机制、流程、目录约定的调整：旧做法 → 新做法（原因）。

### 工程
- 编译结果与警告数、dll/pck 的 md5 与尺寸、备份文件名、是否装机、是否推送创意工坊及版本号变化。
```
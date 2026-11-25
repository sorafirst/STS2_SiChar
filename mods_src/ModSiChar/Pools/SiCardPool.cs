using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Pools;

public sealed class SiCardPool : CustomCardPoolModel
{
    public override string Title => "si";
    // EnergyColorName 不要覆盖成 "si"：BaseLib 的 CustomCardPoolModel 已经返回
    // CustomEnergyIconPatches.GetEnergyColorName(Id)（形如 CARD_POOL∴SICHAR-SI_CARD_POOL），
    // 那个分隔符正是 CustomEnergyIconPatches.IconPatch / TextIconPatch 的触发条件。
    // 写成纯 "si" 会让补丁直接放行，游戏回退去读 ui_atlas.sprites/card/energy_si.tres（不存在）-> 图标空白。
    public override string CardFrameMaterialPath => "card_frame_green";
    public override float H => 0.35f;
    public override float S => 0.55f;
    public override float V => 1.12f;
    public override bool IsShared => false;
    public override bool IsColorless => false;
    public override Color DeckEntryCardColor => new Color("2E8B74");

    // 卡面左上角 74px 能量宝珠与描述里的 24px 小图标都走直连路径。
    // 注意：res://images/atlases/**.sprites/**.tres 是游戏 AtlasResourceLoader 拦截的虚拟路径，
    // 切图数据实际来自 <atlas>.tpsheet，mod 放 .tres 根本不会被读；所以必须用 BaseLib 这两个直连属性。
    public override string BigEnergyIconPath => "res://SiChar/art/si_energy_icon.png";
    public override string TextEnergyIconPath => "res://images/packed/sprite_fonts/si_energy_icon.png";

    // 20 张的规模不是随便定的，是三个硬下限推出来的：
    // 1) 商店 MerchantInventory._coloredCardTypes = { Attack, Attack, Skill, Skill, Power }，
    //    5 个角色卡位全程去重、且只抽非 Basic —— 非基础 Attack ≥2、Skill ≥2、Power ≥1；
    // 2) 「满屋芝士」Gorge() 要 8 张互不重复的 Common；
    // 3) 奖励界面按稀有度 roll，每个可抽稀有度必须都有候选，否则 CardReward.Populate 抛异常。
    // 当前分布：Basic 4 / Common 9 / Uncommon 10 / Rare 6 / Token 1
    protected override CardModel[] GenerateAllCards() => new CardModel[]
    {
        ModelDb.Card<SiStrike>(),
        ModelDb.Card<SiDefend>(),
        ModelDb.Card<SiSeal>(),
        ModelDb.Card<SiFurnace>(),
        ModelDb.Card<SiRest>(),
        ModelDb.Card<SiDust>(),
        ModelDb.Card<SiAbyssWalk>(),
        ModelDb.Card<SiBurst>(),
        ModelDb.Card<SiForbiddenZone>(),
        ModelDb.Card<SiGrandBridge>(),
        ModelDb.Card<SiXirangForge>(),
        ModelDb.Card<SiUnfading>(),
        ModelDb.Card<SiMirror>(),
        ModelDb.Card<SiDragon>(),
        ModelDb.Card<SiQuell>(),
        ModelDb.Card<SiCleanseNode>(),
        ModelDb.Card<SiBeastHeart>(),
        ModelDb.Card<SiCollapse>(),
        ModelDb.Card<SiPivot>(),
        ModelDb.Card<SiFortune>(),
        ModelDb.Card<SiStratagem>(),
        ModelDb.Card<SiQuench>(),
        ModelDb.Card<SiCadence>(),
        ModelDb.Card<SiBrushTip>(),
        ModelDb.Card<SiInkDownpour>(),
        ModelDb.Card<SiContest>(),
        ModelDb.Card<SiInkFall>(),
        ModelDb.Card<SiInkBreak>(),
        ModelDb.Card<SiLightDye>(),
        ModelDb.Card<SiDipInk>(),
        ModelDb.Card<SiFirstStroke>(),
        ModelDb.Card<SiAssuredMind>(),





        ModelDb.Card<SiInkSurge>(),
        ModelDb.Card<SiInkArray>(),
        ModelDb.Card<SiRedraw>(),
        ModelDb.Card<SiFlow>(),
        ModelDb.Card<SiCoop>(),
        ModelDb.Card<SiCadenceFused>(),
        ModelDb.Card<SiFortuneFused>(),
        ModelDb.Card<SiQuenchFused>(),
        ModelDb.Card<SiStratagemFused>(),
        ModelDb.Card<SiCadenceFusedAttack>(),
        ModelDb.Card<SiFortuneFusedAttack>(),
        ModelDb.Card<SiQuenchFusedAttack>(),
        ModelDb.Card<SiStratagemFusedAttack>(),
        ModelDb.Card<SiSoilPour>(),
        ModelDb.Card<SiInkTrace>(),

        // 第二批补齐 2 费档、虚弱来源、0 费循环、虚化与消耗出口。
        ModelDb.Card<SiRammedEarth>(),
        ModelDb.Card<SiStrata>(),
        ModelDb.Card<SiDustCloud>(),
        ModelDb.Card<SiChannel>(),
        ModelDb.Card<SiLooseSoil>(),
        ModelDb.Card<SiDine>(),

        // 第三批：能力牌减费、息壤加价/减价、格挡保留、消耗流力量、壤袭重放。
        ModelDb.Card<SiTactics>(),
        ModelDb.Card<SiThrottle>(),
        ModelDb.Card<SiBorrowMight>(),
        ModelDb.Card<SiTerrace>(),
        ModelDb.Card<SiSurge>(),
        ModelDb.Card<SiBide>(),
        ModelDb.Card<SiOverload>(),
        ModelDb.Card<SiReforge>(),

        // 罕见 · 墨痕体系扩展（7 张）
        ModelDb.Card<SiDenseInk>(),
        ModelDb.Card<SiLeadEdge>(),
        ModelDb.Card<SiCleverFellow>(),
        ModelDb.Card<SiStoke>(),
        ModelDb.Card<SiKindling>(),
        ModelDb.Card<SiLiftBrush>(),
        ModelDb.Card<SiRubbing>(),
        ModelDb.Card<SiTopple>(),
        ModelDb.Card<SiInkDye>(),
        ModelDb.Card<SiUnroll>(),
        ModelDb.Card<SiOffering>(),
        ModelDb.Card<SiReturnEdge>(),
        ModelDb.Card<SiGrind>(),
        ModelDb.Card<SiInkWard>(),
        ModelDb.Card<SiLastStroke>(),
        // 罕见 · 能量体系（2 张）
        ModelDb.Card<SiOverdraft>(),
        ModelDb.Card<SiRaceClock>(),
        // 罕见 · 化物体系扩展（2 张）
        ModelDb.Card<SiSymbiosis>(),
        ModelDb.Card<SiTransplant>(),
        ModelDb.Card<SiEcho>(),
        ModelDb.Card<SiStandIn>(),
        ModelDb.Card<SiYuanYuan>(),
        ModelDb.Card<SiSharedShadow>(),
        ModelDb.Card<SiAgentFavor>(),
        ModelDb.Card<SiSpoilsport>(),
        ModelDb.Card<SiWhirlwindShift>(),
        ModelDb.Card<SiMountainsInInk>(),
        ModelDb.Card<SiSweepBrush>(),
        ModelDb.Card<SiStrokeOut>(),
        ModelDb.Card<SiMend>(),
        ModelDb.Card<SiBehemothMight>(),
        // 远古（2 张）：不进任何随机池，只从达弗的蒙尘典籍 / 远古事件发放
        ModelDb.Card<SiHeavenlyFurnace>(),
        ModelDb.Card<SiPerpetual>(),
        ModelDb.Card<SiXirang>()
    };
}

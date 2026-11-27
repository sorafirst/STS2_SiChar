using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Pools;

/// <summary>
/// 衍生牌池：只装「息壤」。
///
/// 为什么必须有这个池（踩过的坑）：
/// CardModel.Pool（game_decomp/src/Core/Models/CardModel.cs:306-316）会在
/// ModelDb.AllCardPools 里找「哪个池包含这张卡」，一个都找不到就直接抛
/// InvalidProgramException("Card ... is not in any card pool!")。
/// 而 AllCardPools = AllCharacterCardPools.Concat(AllSharedCardPools)，
/// AllSharedCardPools 在游戏里是硬编码的 7 个原版池（含 TokenCardPool），
/// mod 的池只能靠 BaseLib 的 ModelDbSharedCardPoolsPatch 追加 ——
/// 触发条件就是 IsShared => true。
/// 表现：遗物在战斗开始生成息壤时抛异常，整个回合循环死掉（手牌打不出、结束回合按钮消失）。
///
/// 注意：IsShared => true 时 CustomCardPoolModel 的构造函数会自动把实例
/// 注册进共享池列表，所以这里不需要任何手写注册代码，也不要手动 new 它。
/// </summary>
public sealed class SiTokenPool : CustomCardPoolModel
{
    public override string Title => "sitoken";
    public override bool IsShared => true;
    public override string CardFrameMaterialPath => "card_frame_green";
    public override float H => 0.35f;
    public override float S => 0.55f;
    public override float V => 1.12f;
    public override bool IsColorless => false; // 衍生牌仍按祀的绿色系显示，不是无色牌
    public override Color DeckEntryCardColor => new Color("2E8B74");

    // 与 SiCardPool 同源：卡面 74px 宝珠 + 描述里 24px 小图标。
    public override string BigEnergyIconPath => "res://SiChar/art/si_energy_icon.png";
    public override string TextEnergyIconPath => "res://images/packed/sprite_fonts/si_energy_icon.png";

    protected override CardModel[] GenerateAllCards() => new CardModel[]
    {
        ModelDb.Card<SiXirang>(),
        ModelDb.Card<SiInkSoil>(),
        // 缘缘庄的三张候选伙计：必须先注册进模型数据库，否则
        // ModelDb.Card<T>()（game_decomp/src/Core/Models/ModelDb.cs:560）
        // 会抛 ModelNotFoundException —— 卡面缩略图（HoverTipFactory.FromCard）
        // 和 combat.CreateCard<T>() 都会静默失败。
        ModelDb.Card<SiHandUnstill>(),
        ModelDb.Card<SiLoudVoice>(),
        ModelDb.Card<SiFastRunner>(),
        ModelDb.Card<SiCadence>(),
        ModelDb.Card<SiFortune>(),
        ModelDb.Card<SiQuench>(),
        ModelDb.Card<SiStratagem>(),
        ModelDb.Card<SiCadenceFused>(),
        ModelDb.Card<SiFortuneFused>(),
        ModelDb.Card<SiQuenchFused>(),
        ModelDb.Card<SiStratagemFused>(),
        ModelDb.Card<SiCadenceFusedAttack>(),
        ModelDb.Card<SiFortuneFusedAttack>(),
        ModelDb.Card<SiQuenchFusedAttack>(),
        ModelDb.Card<SiStratagemFusedAttack>(),
    };
}

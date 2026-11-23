using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Cards;

namespace SiChar.Relics;

/// <summary>
/// 重息壤龙泡泡：稀有遗物。所有「需要消耗息壤」的攻击牌 +5 伤害。
/// ModifyDamageAdditive 是查询钩子（卡面预览也会调），这里必须纯函数：只读牌面与卡型，不写任何状态。
/// 「需要消耗息壤」用 SiFuel.RequiresFuel 判定（含被改造盖章的牌），再限攻击牌。
/// </summary>
public sealed class SiDragonBubble : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override string PackedIconPath => "res://SiChar/art/si_relic_dragon_bubble.png";

    protected override string PackedIconOutlinePath => "res://SiChar/art/si_relic_dragon_bubble_outline.png";

    protected override string BigIconPath => "res://SiChar/art/si_relic_dragon_bubble_big.png";

    public SiDragonBubble() : base(false)
    {
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (Owner?.Creature == null || dealer != Owner.Creature || cardSource == null)
        {
            return 0m;
        }

        if (!props.IsPoweredAttack() || cardSource.Type != CardType.Attack)
        {
            return 0m;
        }

        return SiFuel.RequiresFuel(cardSource) ? 5m : 0m;
    }
}

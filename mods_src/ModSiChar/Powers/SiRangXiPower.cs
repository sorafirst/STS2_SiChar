using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 改造给卡牌盖的章 —— 但它不出现在状态栏：IsVisibleInternal 返回 false（原版 AmbergrisPower 同款），
/// 玩家看到的信息全在卡牌自己身上：卡面显示【重放1】，描述写着需要消耗 1 张息壤。
/// 之所以还要留一个 Power 实例，是因为引擎里「这张牌能不能打出」只能由模型钩子回答
/// （Hook.ShouldPlay -> AbstractModel.ShouldPlay），而钩子必须挂在某个模型上；
/// 卡牌实例本身不能带钩子（Affliction 没有 IsPlayable 通道）。
/// StackType 用 Single：多次改造共用同一枚隐形容器，Amount 恒为 1，不会叠加数字。
/// </summary>
public sealed class SiRangXiPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    /// <summary>不进状态栏。去掉这一行，回合开始时就会多出一个「壤袭」图标。</summary>
    protected override bool IsVisibleInternal => false;

    public override string CustomPackedIconPath => "res://SiChar/art/si_ink_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_ink_big.png";

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card == null || Owner?.Player == null || !SiFuel.HasRangXi(card))
        {
            return true;
        }

        return SiFuel.CanPay(Owner.Player, 1, card);
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay?.Card == null || Owner?.Player == null || !SiFuel.HasRangXi(cardPlay.Card))
        {
            return;
        }

        // 重放是「同一笔资源打两次」：CardModel.OnPlayWrapper 在 for (i < playCount) 里
        // 每个 PlayIndex 都发一次 BeforeCardPlayed，但能量/星星只在整组开始时扣一次
        // （同一个 resources 对象）。燃料必须跟能量同口径，否则重放 1 会烧掉 2 张息壤。
        if (!cardPlay.IsFirstInSeries)
        {
            return;
        }

        await SiFuel.Pay(new BlockingPlayerChoiceContext(), Owner.Player, 1, cardPlay.Card);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        SiFuel.ResetRangXi();
        return Task.CompletedTask;
    }
}

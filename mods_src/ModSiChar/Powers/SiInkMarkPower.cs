#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Patches.Localization;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 墨痕：祀的第三体系核心负面状态。
/// 祀的攻击牌对带墨痕的敌人造成伤害时，消耗 1 层，让该次攻击对其额外造成 4 点伤害。
///   · 每张攻击牌对每个敌人最多触发一次 —— 锁在 BeforeAttack 里按「本次攻击」重置，
///     同一次打出的多段攻击共享同一个 AttackCommand，所以后面几段不再加成；换一张牌自动重置。
///   · AoE 对每个敌人分别判定 —— 墨痕挂在敌人身上，每个敌人各持一份状态，互不干扰。
///   · 回合结束不消失 —— 不重写回合钩子，只在战斗结束时随能力一起清空。
///
/// 关键：ModifyDamageAdditive 必须是纯函数。
/// 它是查询钩子，伤害预览 / 数值预估也会调用，而且只在本地跑；
/// 一旦在这里写状态（旧实现把 _grantedPlay 写在这里），预览过一次的那台机器
/// 就会认为「这次打出已经吃过加成」，真结算时返回 0，另一端返回 +4，
/// 两端血量与墨痕层数就此分叉 —— 联机日志里表现为 StateDivergence 断线。
/// 现在按本家 VigorPower 的范式：锁在 BeforeAttack 里开，在 AfterDamageGiven 里关，
/// 查询钩子只读不移交状态。_consumed 只由事件钩子写入，所以两端算出的数字必然一致。
///
/// 墨水是独立能力 SiInkPoolPower，挂在同一个敌人身上，墨痕被清空也带不走它；
/// 这里只负责在触发/收回时把点数交过去。
public sealed class SiInkMarkPower : CustomPowerModel, IAddDumbVariablesToPowerDescription
{
    /// <summary>墨痕的固定加伤：每消耗 1 层额外造成这么多（升级不改变它）。</summary>
    public const decimal BaseDamageBonus = 4m;

    /// <summary>本次攻击锁定的来源牌；只在 BeforeAttack 里写。null 表示当前没有进行中的攻击。</summary>
    private CardModel? _latchedCard;

    /// <summary>本次攻击是否已经兑现过加成；只在事件钩子里写，查询钩子只读。</summary>
    private bool _consumed;

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_ink_mark_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_ink_mark_big.png";

    protected override IEnumerable<DynamicVar> CanonicalVars => new[] { new DynamicVar("BonusDamage", BaseDamageBonus) };

    /// <summary>墨痕的描述要报出水表上限，数字只留一份在 SiInkPoolPower。</summary>
    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        description.Add("PoolSize", SiInkPoolPower.PoolSize.ToString());
    }

    /// <summary>
    /// 攻击开始：给本次攻击开锁。只由玩家方（有 Player 的 Attacker）发起的强化攻击才登记，
    /// 敌人互相打不登记，多段攻击共用这一个 command，因此只会兑现一次。
    /// </summary>
    public override Task BeforeAttack(AttackCommand command)
    {
        if (Owner == null || command.Attacker?.Player == null)
        {
            return Task.CompletedTask;
        }

        if (!command.DamageProps.IsPoweredAttack())
        {
            return Task.CompletedTask;
        }

        if (command.ModelSource is not CardModel card)
        {
            return Task.CompletedTask;
        }

        _latchedCard = card;
        _consumed = false;
        return Task.CompletedTask;
    }

    /// <summary>
    /// 加法段：纯函数。只读状态，绝不写入 —— 预览与真结算算出来必须是同一个数。
    /// 多段攻击的每一段都会进这里，但第一段落地后 _consumed 就被事件钩子置位，后几段自然是 0。
    /// </summary>
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (Owner == null || target != Owner)
        {
            return 0m;
        }

        if (!props.IsPoweredAttack() || cardSource == null)
        {
            return 0m;
        }

        // 只有祀打出的伤害吃墨痕，敌人互相打不触发。
        if (dealer?.Player == null)
        {
            return 0m;
        }

        if (Amount <= 0m || _consumed || !ReferenceEquals(cardSource, _latchedCard))
        {
            return 0m;
        }

        return BaseDamageBonus + GrindBonus(dealer);
    }

    /// <summary>
    /// 伤害落地的那一刻就结算：确认这几点真的打在身上（纯预览 / 被完全挡下不算）后，
    /// 立刻扣 1 层、墨池 +1、派发墨守。
    /// 为什么不等到 AfterCardPlayed：把敌人一击打死时，它身上的能力会被一起移除，
    /// AfterCardPlayed 根本不会派发到这个能力上 —— 结果就是击杀时墨痕不扣、墨守也不给格挡。
    /// </summary>
    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (target != Owner || cardSource == null || result.TotalDamage <= 0)
        {
            return;
        }

        if (_consumed || !ReferenceEquals(cardSource, _latchedCard))
        {
            return;
        }

        _consumed = true;
        MegaCrit.Sts2.Core.Logging.Log.Info($"[SiChar][ink] mark consumed on {Owner?.Name} by {cardSource?.Id?.Entry}");
        await ConsumeAndResolveWard(choiceContext, cardSource);
    }

    /// <summary>扣 1 层墨痕、墨水 +1，并让攻击者的墨守结算一次格挡。</summary>
    private async Task ConsumeAndResolveWard(PlayerChoiceContext choiceContext, CardModel? cardSource)
    {
        if (Amount > 0m)
        {
            Flash();
            await PowerCmd.Decrement(this);
        }

        await SiInkPoolPower.AddInk(choiceContext, Owner, 1, cardSource?.Owner);

        Creature? attacker = cardSource?.Owner?.Creature;
        await SiInkWardPower.Resolve(choiceContext, attacker);
        await SiMendPower.Award(choiceContext, attacker, cardSource);
    }

    /// <summary>
    /// 这张牌结算完：清掉本次攻击的锁。若引擎没有派发那次伤害事件（未落地），
    /// 这里按「确实吃到了加成」兜底再结一次，保证锁不会残留到下一张牌。
    /// </summary>
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!ReferenceEquals(cardPlay.Card, _latchedCard))
        {
            return;
        }

        // 只处理「这张牌真的打过我」的情况：AfterCardPlayed 会派发给场上的每个墨痕能力，
        // 不加这个判定的话，打 A 会让所有敌人各扣 1 层墨痕、各加 1 点墨水。
        if (cardPlay.Target != Owner)
        {
            return;
        }

        bool consumed = _consumed;
        CardModel? card = _latchedCard;
        _latchedCard = null;
        _consumed = false;

        // 正常路径已经在 AfterDamageGiven 里结算过（consumed == true）；
        // 这里只处理「加成发出去了但伤害事件没派发到本能力」的兜底。
        if (consumed || Owner == null)
        {
            return;
        }

        await ConsumeAndResolveWard(choiceContext, card);
    }

    /// <summary>研磨：持有者的每一层让墨痕加成多 1 点（默认 +4 点 / 层）。横剑走笔直接读它手算加伤。</summary>
    public static decimal GrindBonus(Creature? dealer)
    {
        SiGrindPower? grind = dealer?.GetPower<SiGrindPower>();
        return grind == null || grind.Amount <= 0m ? 0m : grind.Amount;
    }
}


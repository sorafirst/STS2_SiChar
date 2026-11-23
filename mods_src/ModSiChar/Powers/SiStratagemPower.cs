using BaseLib.Abstracts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 用奇：能力本体。每打出一张攻击牌触发一次。
///   ≥ 3 每次触发获得 1 格挡；
///   ≥ 6 每回合第一次触发时，对同一目标额外造成 6 点伤害（回合起点复位，整场累计不写档）；
///   ≥ 10 伤害公式换成 1 + 总层数×2（不再附加额外一击）。
/// 伤害统一 Unpowered，不吃力量，避免和化物之外的力量体系互相放大。
/// </summary>
public sealed class SiStratagemPower : SiMinionPower
{
    /// <summary>本回合的「首次触发」是否已经用掉；BeforeSideTurnStart 复位，回合外不触发。</summary>
    private bool _bonusFiredThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>悬停里显示的当前单次伤害：≥10 层固定 1 + 层数×2，否则 BaseValue + 层数。</summary>
    protected override int ValueForDescription
    {
        get
        {
            int total = TotalStacks;
            return total >= 10 ? 1 + total * 2 : BaseValue + total;
        }
    }

    public override string CustomPackedIconPath => "res://SiChar/art/si_stratagem_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_stratagem_big.png";

    private int Total => TotalStacks;

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == CombatSide.Player && participants.Contains(Owner))
        {
            _bonusFiredThisTurn = false;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == null || cardPlay.Card.Owner != Owner.Player || cardPlay.Card.Type != CardType.Attack)
        {
            return;
        }

        IReadOnlyList<Creature> enemies = Owner?.CombatState?.HittableEnemies;
        if (enemies == null || enemies.Count == 0)
        {
            return;
        }

        int total = Total;
        // ≥ 10 按规格固定 1 + 层数×2；未到阈值才吃升级的基础值（1 / 2）。
        decimal damage = total >= 10 ? 1m + total * 2m : BaseValue + total;

        Flash();
        Creature target = Owner.Player.RunState.Rng.CombatTargets.NextItem(enemies.Where(e => e.IsAlive).ToList());
        if (target != null)
        {
            await CreatureCmd.Damage(choiceContext, target, damage, ValueProp.Unpowered, Owner);

            // ≥ 6：每回合第一张攻击牌额外补 6 点，打在同一个目标上。
            if (total >= 6 && !_bonusFiredThisTurn)
            {
                _bonusFiredThisTurn = true;
                await CreatureCmd.Damage(choiceContext, target, 6m, ValueProp.Unpowered, Owner);
            }
        }

        if (total >= 3)
        {
            await CreatureCmd.GainBlock(Owner, 1m, ValueProp.Unpowered, null);
        }
    }
}

using BaseLib.Abstracts;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Powers;

/// <summary>
/// 行度：能力本体。回合结束对所有可命中敌人造成伤害。
///   ≥ 6：伤害公式换成 2 + 总层数×2；
///   ≥ 3：场上只剩一个可命中敌人时伤害翻倍；
///   ≥ 10：每第 3 个回合结束额外再响一次（回合计数本场累计，不写档）。
/// 单体翻倍先算在基础伤害上，两轮触发共用同一个数值，避免第二响吃到"敌人已经死掉"的变动。
/// </summary>
public sealed class SiCadencePower : SiMinionPower
{
    private int _turnsEnded;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

/// <summary>悬停里显示的当前 AoE 伤害：≥6 层固定 2 + 层数×2，否则 BaseValue + 层数。</summary>
    protected override int ValueForDescription
    {
        get
        {
            int total = TotalStacks;
            return total >= 6 ? 2 + total * 2 : BaseValue + total;
        }
    }

    public override string CustomPackedIconPath => "res://SiChar/art/si_cadence_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_cadence_big.png";

    private int Total => TotalStacks;

    public override async Task BeforeSideTurnEndEarly(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (Owner?.Player == null || !participants.Contains(Owner))
        {
            return;
        }

        _turnsEnded++;

        List<Creature> enemies = (Owner.CombatState?.HittableEnemies ?? new List<Creature>())
            .Where(enemy => enemy.IsAlive)
            .ToList();
        if (enemies.Count == 0)
        {
            return;
        }

        int total = Total;
        // ≥ 6 按规格固定 2 + 层数×2；未到阈值才吃升级的基础值（1 / 2）。
        decimal damage = total >= 6 ? 2m + total * 2m : BaseValue + total;
        if (total >= 3 && enemies.Count == 1)
        {
            damage *= 2m;
        }

        await Ring(choiceContext, enemies, damage);

        if (total >= 10 && _turnsEnded % 3 == 0)
        {
            await Ring(choiceContext, enemies.Where(enemy => enemy.IsAlive).ToList(), damage);
        }
    }

    private async Task Ring(
        PlayerChoiceContext choiceContext,
        List<Creature> enemies,
        decimal damage)
    {
        if (enemies.Count == 0)
        {
            return;
        }

        Flash();
        foreach (Creature enemy in enemies)
        {
            await CreatureCmd.Damage(choiceContext, enemy, damage, ValueProp.Unpowered, Owner);
        }
    }
}

#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 回锋：每次消耗 1 张息壤，随机给一名敌人 Amount 层墨痕。
/// 层数走 Counter，两张回锋 = 一次消耗给 2 层（不是触发两次），与怒潮同构。
/// 敌人从 CombatState.HittableEnemies 里随机取，取不到（没有可打目标）就不施加。
/// </summary>
public sealed class SiReturnEdgePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_return_edge_power_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_return_edge_power_big.png";

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!SiFuel.IsFuel(card))
        {
            return;
        }

        if (Owner == null || Owner.Player == null || card.Owner != Owner.Player || Amount <= 0m)
        {
            return;
        }

        IReadOnlyList<Creature>? enemies = Owner.CombatState?.HittableEnemies;
        if (enemies == null || enemies.Count == 0)
        {
            return;
        }

        Creature? target = Owner.Player.RunState.Rng.CombatTargets.NextItem(enemies);
        if (target == null)
        {
            return;
        }


        Flash();
        await SiInk.Apply(choiceContext, target, Amount, null);
    }
}

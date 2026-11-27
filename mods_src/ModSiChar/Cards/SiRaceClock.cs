#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 争分夺秒：2 费 / 罕见 / 攻击 / 任意敌人。造成 22（28）点伤害。
/// 本回合每获得 1 点额外能量，此牌费用降低 1 点（降到 0 为止）。
///
/// 「额外能量」= 任何走 PlayerCmd.GainEnergy 的进账：用餐（EnergyNextTurnPower 在 AfterEnergyReset 里
/// GainEnergy）、枢转、透支、遗物与药水给的都算；回合开始的基础回能走的是 PlayerCombatState.ResetEnergy()，
/// 不经过这条命令，所以天然不计入。
///
/// 计数按「玩家自己的回合号」打戳，不靠回合起点钩子清零 —— 用餐的进账发生在 AfterEnergyReset，
/// 早于 AfterPlayerTurnStart，如果那时清零就会把开局补的能量算丢。TurnNumber 在换边时就已经自增
/// （CombatManager.cs:1887），所以开局补的能量正确落在新回合这一边。
/// </summary>
public sealed class SiRaceClock : SiCardModel
{
    private int _turnStamp = -1;
    private decimal _extraEnergy;

    public SiRaceClock() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(18m, ValueProp.Move)
    };

    private int CurrentTurn => Owner?.PlayerCombatState?.TurnNumber ?? -1;

    private void SyncTurn()
    {
        int turn = CurrentTurn;
        if (_turnStamp != turn)
        {
            _turnStamp = turn;
            _extraEnergy = 0m;
        }
    }

    public override decimal ModifyEnergyGain(Player player, decimal amount)
    {
        if (player != null && player == Owner && amount > 0m)
        {
            SyncTurn();
            _extraEnergy += amount;
        }

        return amount;
    }

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!ReferenceEquals(card, this) || originalCost <= 0m)
        {
            return false;
        }

        SyncTurn();
        if (_extraEnergy <= 0m)
        {
            return false;
        }

        decimal reduced = originalCost - _extraEnergy;
        modifiedCost = reduced < 0m ? 0m : reduced;
        return true;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}

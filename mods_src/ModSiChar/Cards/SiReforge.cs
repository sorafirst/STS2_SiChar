using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 改造：1 费 / 稀有 / 攻击 / 单体敌人。
/// 造成 9 点伤害，然后选一张手牌获得【壤袭】：这张牌获得重放 1，
/// 但从此需要消耗 1 张息壤才能打出（手里没息壤就点不动）。
/// 实现分两半：重放直接写 BaseReplayCount（和原版宝石/变形同一条路），
/// 「需要燃料」与「打出时扣燃料」在 SiRangXiPower 的 ShouldPlay / BeforeCardPlayed。
/// 重放是整场战斗的：那张牌每次打出都多结算一次，所以贴在低费高价值牌上才赚。
/// </summary>
public sealed class SiReforge : SiCardModel
{
    public SiReforge() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(9m, ValueProp.Move),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        List<CardModel> hand = PileType.Hand.GetPile(Owner).Cards.ToList();
        if (hand.Count == 0)
        {
            return;
        }

        IEnumerable<CardModel> picked = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1),
            c => c != this && !c.Keywords.Contains(CardKeyword.Unplayable) && !SiFuel.RequiresFuel(c),
            this);

        CardModel target = picked?.FirstOrDefault();
        if (target == null)
        {
            return;
        }

        target.BaseReplayCount += 1;
        SiFuel.MarkRangXi(target);
        await PowerCmd.Apply<SiRangXiPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        CardCmd.Preview(target);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

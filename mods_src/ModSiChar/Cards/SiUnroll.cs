using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace SiChar.Cards;

/// <summary>
/// 展卷：0 费 / 罕见 / 技能 / 自身。抽 2 张牌（升级 3 张），不带消耗。
/// 平衡改动：加「本回合未消耗过息壤才能打出」的限制。
/// 它原本是 0 费无条件的 2 抽，燃料流烧完燃料后还能靠它继续接牌；
/// 加上限制之后，它只能当「开局接牌」，不能再给燃料流的爆发回合补牌。
/// </summary>
public sealed class SiUnroll : SiCardModel
{
    public SiUnroll() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2)
    };

    /// <summary>本回合只要消耗过息壤，这张牌就不能打（卡面变灰）。</summary>
    protected override bool IsPlayable => Owner == null || !FuelConsumedThisTurn;

    private bool FuelConsumedThisTurn
    {
        get
        {
            if (Owner == null || CombatState == null)
            {
                return false;
            }

            return CombatManager.Instance.History.Entries
                .OfType<CardExhaustedEntry>()
                .Any(en => en.HappenedThisTurn(CombatState) && en.Actor == Owner.Creature && SiFuel.IsFuel(en.Card));
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

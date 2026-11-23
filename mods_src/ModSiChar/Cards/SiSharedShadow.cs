#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 山河共影：定身目标一回合（Stun 只吃掉它下一次行动），并在它身上挂账本。
/// 账本从这一回合开始记伤害，到它第三个回合开始时按 50(75)% 结账。
/// 定身和记账是两件事：定身只影响下一次行动，记账持续到结算完毕。
/// </summary>
public sealed class SiSharedShadow : SiCardModel
{
    public SiSharedShadow() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Percent", 50m),
    };

    /// <summary>卡面只写「定身 + 记录」，机制细节放说明栏。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        SiKeywordTips.Stun(),
        SiKeywordTips.Record(),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        ArgumentNullException.ThrowIfNull(Owner, "Owner");

        await CreatureCmd.Stun(cardPlay.Target);
        await PowerCmd.Apply<SiSharedShadowPower>(choiceContext, cardPlay.Target, 1m, Owner.Creature, this);

        SiSharedShadowPower? ledger = cardPlay.Target.GetPower<SiSharedShadowPower>();
        if (ledger != null)
        {
            ledger.Ratio = DynamicVars["Percent"].BaseValue / 100m;
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Percent"].UpgradeValueBy(25m);
    }
}

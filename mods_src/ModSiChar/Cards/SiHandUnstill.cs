#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 手不停：衍生牌（Token），0 费 / 技能 / 自身 / 消耗。由 缘缘庄 生成，三选一。
/// 打出后获得一个额外回合（敌人不行动），一次性。
/// </summary>
public sealed class SiHandUnstill : SiCardModel
{
    public SiHandUnstill() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiExtraTurnPower>("Partner", 1m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(Owner, "Owner");
        await PowerCmd.Apply<SiExtraTurnPower>(choiceContext, Owner.Creature, DynamicVars["Partner"].BaseValue, Owner.Creature, this);
    }
}

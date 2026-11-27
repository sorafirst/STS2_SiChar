#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 淡染：1 费 / 普通 / 技能 / 任意敌人。获得 7（8）点格挡，对目标施加 1（2）层墨痕。
/// 守一格再落一笔，是墨痕流早期的起手牌：不亏节奏，也不靠弃牌或消耗做条件。
/// </summary>
public sealed class SiLightDye : SiCardModel
{
    public SiLightDye() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy) { }

    public override bool GainsBlock => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new BlockVar(7m, ValueProp.Move),
        new PowerVar<SiInkMarkPower>("InkMark", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<SiInkMarkPower>(
            choiceContext, cardPlay.Target, DynamicVars["InkMark"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(1m);
        DynamicVars["InkMark"].UpgradeValueBy(1m);
    }
}

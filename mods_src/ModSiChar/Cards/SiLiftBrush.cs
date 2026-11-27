#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Keywords;

namespace SiChar.Cards;

/// <summary>
/// 收笔：1 费（升级 0）/ 罕见 / 技能 / 任意敌人。
/// 消耗目标身上所有墨痕，每消耗 1 层抽 1 张牌。
/// 墨痕本身是「留着才有 +4」的资源，这张牌把存量一次性换成牌 —— 层数越多越像抽牌引擎。
/// 目标没有墨痕时什么都不发生（不抽牌）。
/// </summary>
public sealed class SiLiftBrush : SiCardModel
{
    public SiLiftBrush() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(1)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        int stacks = await SiInk.Consume(choiceContext, cardPlay.Target, Owner);
        if (stacks <= 0)
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, stacks, Owner);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

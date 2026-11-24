using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 点睛之笔：2 费 / 技能 / 消耗（升级去掉消耗）。
/// 选择手牌中最多 1（升级 2）张化物牌，使其获得「重放 1」。可以一张都不选。
/// </summary>
public sealed class SiBrushTip : SiCardModel
{
    public SiBrushTip() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar> { new IntVar("Stacks", 1m) };

    protected override bool IsPlayable => Owner == null || PileType.Hand.GetPile(Owner).Cards.Any(SiCreaUtil.IsCrea);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int max = DynamicVars["Stacks"].IntValue;
        List<CardModel> picked = (await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 0, max),
            SiCreaUtil.IsCrea,
            this)).ToList();

        foreach (CardModel card in picked)
        {
            card.BaseReplayCount += 1;
            CardCmd.Preview(card);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stacks"].UpgradeValueBy(1m);       // 1 → 2
        RemoveKeyword(CardKeyword.Exhaust);
    }
}

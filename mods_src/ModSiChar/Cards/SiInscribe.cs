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
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 铭刻：1 费 / 稀有 / 技能 / 消耗（升级去掉消耗）。
/// 选择手牌中的 2 张**同名**化物牌：其中一张强化为「铭刻版」，另一张被消耗。
/// </summary>
public sealed class SiInscribe : SiCardModel
{
    public SiInscribe() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromPower<SiWriteIntentPower>() };

    protected override bool IsPlayable =>
        Owner == null || PileType.Hand.GetPile(Owner).Cards.Count(card => IsBaseCrea(card)) >= 2;

    internal static bool IsBaseCrea(CardModel? card)
    {
        return card is SiCadence or SiFortune or SiQuench or SiStratagem;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel? first = (await CardSelectCmd.FromHand(
            choiceContext, Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
            IsBaseCrea, this)).FirstOrDefault();

        if (first == null)
        {
            return;
        }

        Type type = first.GetType();
        CardModel? second = (await CardSelectCmd.FromHand(
            choiceContext, Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
            card => card != first && card.GetType() == type, this)).FirstOrDefault();

        if (second == null)
        {
            return;
        }

        await CardCmd.Exhaust(choiceContext, second);

        if (first is SiCadence) await CardCmd.TransformTo<SiCadenceInscribed>(first);
        else if (first is SiFortune) await CardCmd.TransformTo<SiFortuneInscribed>(first);
        else if (first is SiQuench) await CardCmd.TransformTo<SiQuenchInscribed>(first);
        else if (first is SiStratagem) await CardCmd.TransformTo<SiStratagemInscribed>(first);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}

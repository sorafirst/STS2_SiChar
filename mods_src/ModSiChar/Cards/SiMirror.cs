using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 壤镜：1 费 / 稀有 / 技能。
/// 复制手牌中所有息壤，复制品就是普通息壤（不额外挂任何关键词）。
/// 本体带「消耗」，避免一局里反复复用。
/// 升级：本体改用「保留」（换掉消耗，息壤攒多之后可以留着下一回合再放）。
///
/// 复制走 CardModel.CreateClone() + CardPileCmd.AddGeneratedCardToCombat(..., PileType.Hand, Owner)，
/// 与原生双持 DualWield.cs:35 一致。
/// </summary>
public sealed class SiMirror : SiCardModel
{
    public SiMirror()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    /// <summary>
    /// 本体恒带「消耗」，升级也不摘——这是强度闸门，防止一局里反复复印息壤。
    /// 升级只额外加「保留」（同 Wisp.cs:15/31：Canonical Exhaust + OnUpgrade AddKeyword(Retain)），
    /// 两个关键词并存是设计意图：留着不烧，等你挑合适的那回合打出去，打了就烧掉。
    /// </summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Exhaust,
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 先快照：边遍历手牌边往里加牌会漏/重复。
        List<SiXirang> fuels = CardPile.GetCards(Owner, PileType.Hand).OfType<SiXirang>().ToList();

        foreach (SiXirang fuel in fuels)
        {
            await CardPileCmd.AddGeneratedCardToCombat(fuel.CreateClone(), PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}

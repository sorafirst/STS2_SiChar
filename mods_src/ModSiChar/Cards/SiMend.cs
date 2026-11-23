using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 修补：1 费 / 稀有 / 技能 / 自身。
/// 把三个牌堆里的墨壤全部当材料烧掉（手牌 + 弃牌堆 + 抽牌堆），每层化物的层数 +3（升级 +4）。
/// 与画中争锋的区别：那张只要 1 张燃料且随机挑一个化物，这张要扫干净整个牌堆、但加成给全体。
/// 墨壤本来不消耗（弃置），所以这张是墨壤唯一的"主动回收口"，也是墨壤溢出局的价值出口。
/// 没有墨壤或没有化物时不可打出 —— 两头缺一个都是空炮。
/// </summary>
public sealed class SiMend : SiCardModel
{
    private static readonly PileType[] ScannedPiles = { PileType.Hand, PileType.Discard, PileType.Draw };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 3m),
    };

    /// <summary>描述里提到化物，悬停给出定义。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiMend() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    /// <summary>三个牌堆里还剩下的墨壤（快照，出手前取一次）。</summary>
    private List<CardModel> SoilsInAllPiles()
    {
        Player? owner = Owner;
        if (owner == null)
        {
            return new List<CardModel>();
        }

        return CardPile.GetCards(owner, ScannedPiles).OfType<SiInkSoil>().Cast<CardModel>().ToList();
    }

    protected override bool IsPlayable => Owner != null && SoilsInAllPiles().Count > 0 && SiMinionRegistry.All(Owner).Count > 0;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 先快照再烧：Exhaust 会改动牌堆集合，边遍历边改会炸。
        List<CardModel> soils = SoilsInAllPiles();
        foreach (CardModel soil in soils)
        {
            await CardCmd.Exhaust(choiceContext, soil);
        }

        int baseStacks = DynamicVars["Stacks"].IntValue;
        foreach (SiMinionPower power in SiMinionRegistry.All(Owner))
        {
            power.AddStacks(power.WithBonus(baseStacks));
        }
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(1m);
}

using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace SiChar.Cards;

/// <summary>
/// 展卷：0 费 / 罕见 / 技能 / 自身。抽 2 张牌（升级 3 张），不带消耗。
/// 全池唯一的干净抽牌：不换燃料、不挂墨痕、不要条件，只负责把手牌接上。
/// 0 费无代价的抽牌在本家属于上沿（本家的 0 费抽 2 多带消耗或弃牌），
/// 所以它的位置很明确 —— 引擎件，不进任何体系的结算链。
/// </summary>
public sealed class SiUnroll : SiCardModel
{
    public SiUnroll() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

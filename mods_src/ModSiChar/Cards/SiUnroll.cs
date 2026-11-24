using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 展卷：0 费 / 罕见 / 技能 / 自身。消耗 1 张息壤，抽 3 张牌（升级 4 张）。
/// 全池最干净的抽牌，但燃料是硬门槛：手里没有息壤就打不出（卡面变灰）。
/// 平衡改动：从「0 费无条件抽 2」改成「0 费 + 1 张燃料换抽 3」——
/// 燃料流要用它就必须先有燃料，而不是随时能白嫖过牌。
/// </summary>
public sealed class SiUnroll : SiCardModel
{
    public SiUnroll() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(3)
    };

    /// <summary>描述里提到息壤，悬停直接看到息壤本体。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
    };

    /// <summary>手里没有息壤时不可打出（变灰），与枢转 / 封印 / 壤崩同源。</summary>
    protected override bool IsPlayable => Owner == null || SiFuel.CanPay(Owner, 1, this);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await SiFuel.Pay(choiceContext, Owner, 1, this))
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}

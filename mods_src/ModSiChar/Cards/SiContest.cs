using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 画中争锋：0 费 / 罕见 / 技能 / 消耗。
/// 消耗手牌 1 张息壤，随机挑一个场上化物加 3 层（升级 4），同样叠加它自己的局外红利。
/// 0 费 + 自身消耗，所以是"有燃料时的免费加速"，代价是随机性与烧掉一张息壤。
/// </summary>
public sealed class SiContest : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 3m),
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Exhaust,
    };

    /// <summary>描述里提到化物，悬停给出定义（与化物牌自身的悬停框一致）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiContest()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override bool IsPlayable => (Owner == null || SiFuel.CanPay(Owner, 1, this)) && SiMinionRegistry.All(Owner).Count > 0;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<SiMinionPower> pool = SiMinionRegistry.All(Owner);
        if (pool.Count == 0)
        {
            return;
        }

        if (!await SiFuel.Pay(choiceContext, Owner, 1, this))
        {
            return;
        }

        SiMinionPower target = Owner.RunState.Rng.CombatTargets.NextItem(pool);
        target?.AddStacks(target.WithBonus(DynamicVars["Stacks"].IntValue));
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stacks"].UpgradeValueBy(1m);
    }
}

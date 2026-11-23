using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 移花接木：1 费 / 罕见 / 技能 / 自身。
/// 把层数最多的化物的 N 层转给层数最少的化物（N = 1，升级 2）。
/// 本家没有「从能力列表里选目标」的 UI 通道（CardSelectCmd 只认卡牌），
/// 所以做成确定性自动结算：最多 → 最少；可打条件同此判定。
/// </summary>
public sealed class SiTransplant : SiCardModel
{
    public SiTransplant()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 1m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    protected override bool IsPlayable => Owner == null || PickPair() != null;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    private (SiMinionPower From, SiMinionPower To)? PickPair()
    {
        if (Owner == null)
        {
            return null;
        }

        List<SiMinionPower> all = SiMinionRegistry.All(Owner);
        if (all.Count < 2)
        {
            return null;
        }

        SiMinionPower from = all[0];
        SiMinionPower to = all[0];
        foreach (SiMinionPower power in all)
        {
            if (power.Stacks > from.Stacks) from = power;
            if (power.Stacks < to.Stacks) to = power;
        }

        if (ReferenceEquals(from, to) || from.Stacks <= 0)
        {
            return null;
        }

        return (from, to);
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (PickPair() is not { } pair)
        {
            return Task.CompletedTask;
        }

        int amount = System.Math.Min(DynamicVars["Stacks"].IntValue, pair.From.Stacks);
        if (amount <= 0)
        {
            return Task.CompletedTask;
        }

        pair.From.RemoveStacks(amount);
        pair.To.AddStacks(amount);
        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(1m);
}

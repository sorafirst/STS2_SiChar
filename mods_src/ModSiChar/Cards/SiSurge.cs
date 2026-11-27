using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 怒潮：3 费（升级 2 费）/ 稀有 / 能力 / 自身。
/// 本场战斗中，你每消耗 1 张息壤就获得 1 层力量。
/// 与禁区（叠伤害）配对：禁区把燃料换成伤害，怒潮把燃料换成永久成长，
/// 两者共享同一个 AfterCardExhausted 触发点，所以「封印烧材料」也会长力量。
/// 升级只减费 —— 层数不随升级变化，卡面不会出现双值。
/// </summary>
public sealed class SiSurge : SiCardModel
{
    public SiSurge() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Strength", 1m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiSurgePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Strength"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

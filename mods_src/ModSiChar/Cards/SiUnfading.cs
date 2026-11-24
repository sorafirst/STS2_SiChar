using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace SiChar.Cards;

/// <summary>
/// 丹青不渝：0 费稀有「能力牌」，但效果是一次性爆发（2 能量 → 2 张息壤）。
/// 类型用 Power 是为了卡面框与稀有度观感，不挂常驻 PowerModel——
/// 所以打出后能力栏没有图标，不要当成漏做。
/// 平衡改动：抽牌从 2 张降为 1 张（0 费同时给能量 + 燃料 + 过牌，四份收益太超模）。
/// 升级：能量 2 → 3。
/// </summary>
public sealed class SiUnfading : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        // 自定义变量：张数没有现成的 Var 类型，名字要跟本地化里的 {Xirang:diff()} 对上。
        new DynamicVar("Xirang", 2m),
        new EnergyVar(2),
        new CardsVar(1),
    };

    public SiUnfading()
        : base(0, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

        for (int i = 0; i < DynamicVars["Xirang"].IntValue; i++)
        {
            await SiXirang.CreateInHand(Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1m);
    }
}

using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 巨兽心脏：罕见 / 能力牌 / 1 费。
/// 回合结束时，手牌中每有 1 张息壤，获得 2（升级 3）点格挡。
/// 数值挂在能力上而不是卡上 —— 两张巨兽心脏会叠加成「每张息壤两份格挡」，
/// 与原版覆甲（PlatingPower）的多层叠加逻辑一致。
/// </summary>
public sealed class SiBeastHeart : SiCardModel
{
    public SiBeastHeart() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        // 变量名用 "BlockPerXirang" 而不是默认的 "SiBeastHeartPower"，本地化里就写成 {BlockPerXirang:diff()}
        new PowerVar<SiBeastHeartPower>("BlockPerXirang", 2m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiBeastHeartPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["BlockPerXirang"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade() => DynamicVars["BlockPerXirang"].UpgradeValueBy(1m);
}

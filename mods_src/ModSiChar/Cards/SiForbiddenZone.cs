using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 禁区：稀有 / 能力牌 / 1 费。
/// 每次消耗一张息壤，对随机一名敌人造成 5（升级 8）点伤害。
/// 数值挂在能力上而不是卡上 —— 打出后由 SiForbiddenZonePower 决定每次触发多少，
/// 这样多张禁区会叠加成「消耗一次，打两下」。
/// </summary>
public sealed class SiForbiddenZone : SiCardModel
{
    public SiForbiddenZone() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        // 变量名用 "Damage" 而不是默认的 "SiForbiddenZonePower"，本地化里就写成 {Damage:diff()}
        new PowerVar<SiForbiddenZonePower>("Damage", 5m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiForbiddenZonePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Damage"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade() => DynamicVars["Damage"].UpgradeValueBy(3m);
}

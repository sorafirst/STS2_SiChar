#nullable enable
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 透支：0 费 / 罕见 / 技能 / 自身。
/// 获得 2（升级后 3）点能量，下回合少获得 1 点能量。
/// 0 费换 2 费是本套最直白的节奏件：本回合多打两张，代价在下一回合开头结算，
/// 债挂在 SiOverdraftPower 上，回合开始时扣能量并自行移除。
/// </summary>
public sealed class SiOverdraft : SiCardModel
{
    public SiOverdraft() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new EnergyVar(2),
        new IntVar("Debt", 1m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        await PowerCmd.Apply<SiOverdraftPower>(
            choiceContext, Owner.Creature, DynamicVars["Debt"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m);
}

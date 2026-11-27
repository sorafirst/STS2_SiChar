using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 运筹：2 费 / 罕见 / 能力 / 自身。
/// 本场战斗中你的能力牌费用 -1（最低 0）。
/// 效果在 SiTacticsPower 的 Late 费用钩子里，层数即减费幅度，多张叠加。
/// 升级改为固有 —— 减费件越早落地越值钱，这比 +1 费更贴体系。
/// </summary>
public sealed class SiTactics : SiCardModel
{
    public SiTactics() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Reduce", 1m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SiTacticsPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Reduce"].BaseValue,
            Owner.Creature,
            this);
    }

    /// <summary>升级：获得固有。引擎里「升级加词条」就是 AddKeyword，和 Afterimage 一致。</summary>
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}

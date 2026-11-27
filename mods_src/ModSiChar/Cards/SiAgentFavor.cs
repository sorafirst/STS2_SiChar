#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 代理人的眷顾：2（升级 1）费 / 稀有 / 能力 / 自身。
/// 场上带任意负面效果的敌人，受到的伤害增加 50%。
/// 与 墨痕 的叠加是乘法：先吃墨痕的 +4（或 墨魅 +6）再加伤，收益比纯数值牌高。
/// </summary>
public sealed class SiAgentFavor : SiCardModel
{
    public SiAgentFavor() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiAgentFavorPower>("Favor", 1m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(Owner, "Owner");
        await PowerCmd.Apply<SiAgentFavorPower>(
            choiceContext, Owner.Creature, DynamicVars["Favor"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

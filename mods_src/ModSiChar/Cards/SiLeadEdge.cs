#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 引锋：1 费 / 罕见 / 攻击 / 任意敌人。造成 12（14）点伤害，对目标施加 2（3）层墨痕。
/// 先打再落笔 —— 这一击不吃自己刚施加的那层墨痕，所以它是纯输血的牌，
/// 数值（1 费 9 伤 = 白板 8 + 1 费的施加额度）刚好卡在罕见档下沿。
/// </summary>
public sealed class SiLeadEdge : SiCardModel
{
    public SiLeadEdge() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(12m, ValueProp.Move),
        new PowerVar<SiInkMarkPower>("InkMark", 2m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await SiInk.Apply(choiceContext, cardPlay.Target, DynamicVars["InkMark"].BaseValue, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["InkMark"].UpgradeValueBy(1m);
    }
}

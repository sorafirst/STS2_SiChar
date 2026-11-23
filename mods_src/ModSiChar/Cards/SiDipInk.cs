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
/// 蘸墨：1 费 / 普通 / 攻击 / 任意敌人。造成 6（9）点伤害，对目标施加 1（2）层墨痕。
/// 普通池里唯一「伤害 + 施加」二合一的导入件 —— 之前普通档只有落墨（纯施加）与淡染（格挡附带），
/// 攻防两端缺了攻击这一端，抽到绝笔/收笔这类收成牌时容易空转。
/// 先打再落笔，与引锋同构：这一击不吃自己刚施加的那层墨痕。
/// 数值对齐本家 Silent 的 PoisonedStab（1 费 6 伤 + 3 毒），墨痕更贵所以层数压到 1。
/// </summary>
public sealed class SiDipInk : SiCardModel
{
    public SiDipInk() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(8m, ValueProp.Move),
        new PowerVar<SiInkMarkPower>("InkMark", 1m)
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

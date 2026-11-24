using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 用奇（化物）：1 费 / 衍生 / 攻击 / 单体 / 保留。造成 10 点伤害。
/// </summary>
public sealed class SiStratagem : SiCardModel
{
    public override int MaxUpgradeLevel => 0;

    /// <summary>化物牌标记（黄色关键词，渲染在描述最上面）+ 保留。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiChar.Keywords.SiKeywords.Huawu, CardKeyword.Retain };

    public SiStratagem() : base(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(10m, ValueProp.Move),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}

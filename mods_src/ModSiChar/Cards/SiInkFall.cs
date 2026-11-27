#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 落墨：1 费 / 普通 / 技能 / 任意敌人。对目标施加 3（4）层墨痕。
/// 墨痕是本作的第三体系核心，标记与兑现分开：这张只负责落笔，伤害要靠攻击牌去点。
/// 卡面关键词走 SiKeywords.InkMark（SICHAR-INKMARK），芯片与悬停说明由 BaseLib 自动拼。
/// </summary>
public sealed class SiInkFall : SiCardModel
{
    public SiInkFall() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark, CardKeyword.Retain };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<SiInkMarkPower>("InkMark", 3m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await PowerCmd.Apply<SiInkMarkPower>(
            choiceContext, cardPlay.Target, DynamicVars["InkMark"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["InkMark"].UpgradeValueBy(1m);
}

#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 山河为墨：1 费 / 罕见 / 技能 / 自身。
/// 获得 6（8）点格挡；场上所有敌人每有 1 层墨痕，额外获得 1（2）点格挡。
/// 与 千层 正好互补：千层吃「打出的攻击次数」，这张吃「已经铺出去但还没兑现的墨痕」，
/// 所以它不消耗墨痕 —— 铺得越厚、这张越像一张免费的防御大招。
///
/// 走 CalculatedBlockVar：卡面 {CalculatedBlock:diff()} 会跟敏捷等修正一起刷新。
/// </summary>
public sealed class SiMountainsInInk : SiCardModel
{
    public SiMountainsInInk() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => Array.Empty<CardKeyword>();

    /// <summary>卡面不挂「墨水」词条，但悬停仍然给出说明。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { HoverTipFactory.FromKeyword(SiKeywords.InkPool) };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CalculationBaseVar(8m),
        new CalculationExtraVar(1m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) => InkOnEnemies(card)),
    };

    /// <summary>全场敌人身上的「墨水」总层数（SiInkPoolPower 的存量，不含墨痕）。</summary>
    private static decimal InkOnEnemies(CardModel card)
    {
        try
        {
            IReadOnlyList<Creature> enemies = card.CombatState?.HittableEnemies ?? Array.Empty<Creature>();
            return enemies.Sum(enemy => enemy.GetPower<SiInkPoolPower>()?.Amount ?? 0m);
        }
        catch
        {
            return 0m;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(Owner, "Owner");

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(null), DynamicVars.CalculatedBlock.Props, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.CalculationExtra.UpgradeValueBy(1m);
    }
}

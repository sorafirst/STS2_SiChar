using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 天有烘炉【改】：远古版烘炉。14 点格挡 + 2 张息壤入手，升级只减 1 费（1 -> 0）。
/// 与基础牌 SiFurnace（天有洪炉，起手牌组那张，4 格挡 1 息壤）是两个独立模型：
/// 基础牌是牌组骨架，不能改成 Ancient，否则开局牌组与商店下限检查都会塌。
/// 只从达弗的蒙尘典籍 / 远古事件发放，不进任何随机池（CardFactory 显式排除 Ancient）。
/// </summary>
public sealed class SiHeavenlyFurnace : SiCardModel
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new BlockVar(14m, ValueProp.Move),
    };

    /// <summary>悬停直接看到息壤本体，玩家不用翻牌库确认产的是什么。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard(ModelDb.Card<SiXirang>()),
    };

    public SiHeavenlyFurnace() : base(1, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await SiXirang.CreateInHand(Owner);
        await SiXirang.CreateInHand(Owner);
    }

    /// <summary>升级只降费：1 -> 0。格挡与产出保持不变，远古牌的强度全在 0 费双息壤上。</summary>
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

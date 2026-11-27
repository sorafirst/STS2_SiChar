#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// 缘缘庄：弹出三选一，只把选中的伙计放进手里，另两张作废。
/// 用 CardSelectCmd.FromChooseACardScreen（本家「选一张」界面，上限 3 张、不可跳过），
/// 三张候选只是临时实例，没进任何牌堆 —— 所以没被选中的两张自然消失，不需要额外清理。
/// 选中的那张走 AddGeneratedCardToCombat 入手：它是普通手牌，玩家想什么时候打就什么时候打，
/// 手不停 的额外回合只在真正打出时才消耗，不会因为选了它就立刻结算。
/// 升级只减费，不改变三个伙计的数值。
/// </summary>
public sealed class SiYuanYuan : SiCardModel
{
    public SiYuanYuan() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Partners", 3m),
    };

    /// <summary>三张伙计的卡面缩略图挂在卡牌左侧（本家 BladeDance 挂 Shiv 的同一通道）。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        HoverTipFactory.FromCard<SiHandUnstill>(),
        HoverTipFactory.FromCard<SiLoudVoice>(),
        HoverTipFactory.FromCard<SiFastRunner>(),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(Owner, "Owner");
        ICombatState? combat = Owner.Creature?.CombatState;
        if (combat == null)
        {
            return;
        }

        List<CardModel> options = new List<CardModel>
        {
            combat.CreateCard<SiHandUnstill>(Owner),
            combat.CreateCard<SiLoudVoice>(Owner),
            combat.CreateCard<SiFastRunner>(Owner),
        };

        CardModel? picked = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, Owner);
        if (picked != null)
        {
            await CardPileCmd.AddGeneratedCardToCombat(picked, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

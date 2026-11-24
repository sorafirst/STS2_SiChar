using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 写意：化物体系唯一的「全局层数」。
///
/// 化物改版（v1.5.0）：原来 4 个化物各自挂 SiMinionPower、各自叠层，玩家抱怨「吃发牌、没操作感」；
/// 现在所有层数收成这一个 Counter，牌面写「写意 N」= 直接 +N 层，与储君的铸造同构。
/// 另外：每场战斗**第一次**获得写意时，先从 4 种化物理选一张加入手牌（化物牌的获取源）。
/// </summary>
public sealed class SiWriteIntentPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_write_intent_icon.png";

    public override string CustomBigIconPath => "res://SiChar/art/si_write_intent_big.png";

    /// <summary>统一的「写意 N」出口；N &lt;= 0 时什么都不做。</summary>
    public static async Task Add(PlayerChoiceContext choiceContext, Player? owner, decimal amount, CardModel? source)
    {
        if (owner?.Creature == null || amount <= 0m)
        {
            return;
        }

        bool firstThisCombat = owner.Creature.GetPower<SiWriteIntentPower>() == null;
        if (firstThisCombat)
        {
            await SummonFirstCrea(choiceContext, owner);
        }

        await PowerCmd.Apply<SiWriteIntentPower>(choiceContext, owner.Creature, amount, owner.Creature, source);
    }

    /// <summary>第一次写意：从 4 种化物理选一张加入手牌。</summary>
    private static async Task SummonFirstCrea(PlayerChoiceContext choiceContext, Player owner)
    {
        try
        {
            // 注意：FromChooseACardScreen 只接受 <= 3 张（>3 直接抛 ArgumentException），
            // 我们有 4 种化物，必须用 FromSimpleGrid。
            CardModel? chosen = (await CardSelectCmd.FromSimpleGrid(
                choiceContext,
                SiRedraw.CreaCandidates(owner),
                owner,
                new CardSelectorPrefs(new LocString("cards", "SICHAR-SI_CREA_PICK_PROMPT"), 1)))
                .FirstOrDefault();

            if (chosen != null)
            {
                await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, owner);
            }
        }
        catch (Exception e)
        {
            Log.Warn("[SiChar][写意] 首次召唤失败: " + e.Message);
        }
    }
}

/// <summary>读全局写意层数的小工具（卡面数值与结算共用）。</summary>
public static class SiWriteIntent
{
    public static decimal Of(Player? player)
    {
        try
        {
            SiWriteIntentPower? power = player?.Creature?.GetPower<SiWriteIntentPower>();
            return power?.Amount ?? 0m;
        }
        catch
        {
            return 0m;
        }
    }

    public static Task Add(PlayerChoiceContext choiceContext, Player? player, decimal amount, CardModel? source)
    {
        return SiWriteIntentPower.Add(choiceContext, player, amount, source);
    }
}

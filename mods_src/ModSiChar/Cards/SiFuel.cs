using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 燃料结算器：整套卡里「消耗几张燃料」只有这一个出口。
/// 燃料有两种：息壤（保留 + 消耗，产自洪炉/灌壤/喷涌…）与墨壤（0 费抽 1，墨痕满水表时生成）。
/// 节流（发免燃料额度）与过载（本回合 +1）都在这里统一结算，
/// 否则每张卡各自 Exhaust 一次时，这两个效果就只能对新牌生效、对旧牌失效。
/// 消耗顺序：先 Exhaust 再退层，保证「禁区」这类监听先看到消耗事件。
///
/// 墨壤与息壤的唯一差别是「手里有几张」的计数：
///   FuelCount  -> 两种都算（付账用）
///   HandCount  -> 只算息壤（借势的「手里每有 1 张息壤」按字面走）
/// </summary>
public static class SiFuel
{
    /// <summary>壤袭登记表：改造标记过的牌实例。战斗结束由 SiRangXiPower 清空。</summary>
    private static readonly HashSet<CardModel> RangXiCards = new HashSet<CardModel>();

    /// <summary>这张牌能不能当燃料烧。新增燃料种类只改这里和 FuelCount/Pay。</summary>
    public static bool IsFuel(CardModel? card) => card is SiXirang or SiInkSoil;

    /// <summary>手牌里所有可烧的燃料，息壤排前面：先花掉能保留的那一种。</summary>
    public static List<CardModel> Fuels(Player owner)
    {
        List<CardModel> hand = CardPile.GetCards(owner, PileType.Hand).Where(IsFuel).ToList();
        return hand.OrderBy(c => c is SiXirang ? 0 : 1).ToList();
    }

    /// <summary>付账口径：息壤 + 墨壤。</summary>
    public static int FuelCount(Player owner) => owner == null ? 0 : Fuels(owner).Count;

    /// <summary>字面口径：只数息壤（借势的「手里每有 1 张息壤」）。</summary>
    public static int HandCount(Player owner)
    {
        if (owner == null)
        {
            return 0;
        }

        return CardPile.GetCards(owner, PileType.Hand).OfType<SiXirang>().Count();
    }

    /// <summary>过载：本回合每张牌的燃料消耗加这么多。</summary>
    public static int Extra(Player owner) => owner?.Creature?.GetPower<SiOverloadPower>()?.Amount ?? 0;

    /// <summary>这张牌这次实际要烧几张（最低 0）：基础 1 加过载加价。</summary>
    public static int Required(Player owner, int baseCount = 1, CardModel? card = null)
    {
        if (owner == null)
        {
            return baseCount;
        }

        return System.Math.Max(0, baseCount + Extra(owner));
    }

    public static bool CanPay(Player owner, int baseCount = 1, CardModel? card = null)
    {
        int cost = Required(owner, baseCount, card);
        return cost <= 0 || FreeCharges(owner) > 0 || cost <= FuelCount(owner);
    }

    /// <summary>付账。手里不够就返回 false 且不动任何牌，调用方据此决定要不要打。</summary>
    public static async Task<bool> Pay(PlayerChoiceContext choiceContext, Player owner, int baseCount = 1, CardModel? card = null)
    {
        if (owner == null)
        {
            return false;
        }

        int cost = Required(owner, baseCount, card);
        if (cost <= 0)
        {
            return true;
        }

        // 节流：这次打出整笔免掉，连过载加价一起吞。额度记在 SiThriftPower 的层数上：
        // 战斗结束能力随尸体清掉，不会再跨战斗生效（旧版是静态字段，只有「改造」能力在场时才会被清）。
        SiThriftPower? thrift = owner.Creature?.GetPower<SiThriftPower>();
        if (thrift != null && thrift.Amount > 0)
        {
            await PowerCmd.ModifyAmount(choiceContext, thrift, -1m, null, card);
            return true;
        }

        List<CardModel> fuels = Fuels(owner).Take(cost).ToList();
        if (fuels.Count < cost)
        {
            return false;
        }

        foreach (CardModel fuel in fuels)
        {
            await CardCmd.Exhaust(choiceContext, fuel);
        }

        return true;
    }

    /// <summary>这张牌本身是否需要燃料才能打出（节流的候选池）。</summary>
    public static bool RequiresFuel(CardModel card)
    {
        if (card == null)
        {
            return false;
        }

        return card is SiBurst or SiPivot or SiStoke or SiDragon or SiContest or SiSeal || HasRangXi(card);
    }

    /// <summary>节流额度还剩几次：直接读能力层数，能力没了就是 0。</summary>
    public static int FreeCharges(Player? owner)
    {
        try
        {
            return owner?.Creature?.GetPower<SiThriftPower>()?.Amount ?? 0;
        }
        catch
        {
            // 卡牌库 / 图鉴里读的是 canonical 模型，Owner 可能不合法；描述是纯装饰，出错就当没有额度。
            return 0;
        }
    }

    /// <summary>身上还压着额度时，需要燃料的牌卡面会显示「无需消耗息壤」。</summary>
    public static bool IsFuelFree(CardModel? card)
    {
        if (card == null || !RequiresFuel(card))
        {
            return false;
        }

        try
        {
            return FreeCharges(card.Owner) > 0;
        }
        catch
        {
            return false;
        }
    }

    public static void MarkRangXi(CardModel card)
    {
        if (card != null)
        {
            RangXiCards.Add(card);
        }
    }

    public static bool HasRangXi(CardModel card) => card != null && RangXiCards.Contains(card);

    public static void ResetRangXi() => RangXiCards.Clear();
}

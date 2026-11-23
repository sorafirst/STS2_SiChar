#nullable enable
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace SiChar.Cards;

/// <summary>
/// 本 mod 自制关键词的说明栏（卡面右侧 tooltip）。
/// 文案在 localization/{zhs,eng}/cards.json 的 SICHAR-KEYWORD.* 下，
/// 与卡牌走同一张 cards 表，所以不用额外注册本地化文件。
/// </summary>
public static class SiKeywordTips
{
    /// <summary>定身：强制敌人眩晕，跳过它下一次行动。</summary>
    public static IHoverTip Stun() => Tip("SICHAR-KEYWORD.STUN_TITLE", "SICHAR-KEYWORD.STUN_BODY");

    /// <summary>记录：山河共影的记账说明。</summary>
    public static IHoverTip Record() => Tip("SICHAR-KEYWORD.RECORD_TITLE", "SICHAR-KEYWORD.RECORD_BODY");

    private static IHoverTip Tip(string titleKey, string bodyKey)
    {
        var body = new LocString("cards", bodyKey);
        return new HoverTip(new LocString("cards", titleKey), body.Exists() ? body.GetFormattedText() : string.Empty);
    }
}

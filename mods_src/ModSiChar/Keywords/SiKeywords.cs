using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace SiChar.Keywords;

/// <summary>
/// 第二体系（化物）的自定义关键词。
/// 机制：ModelDb.Init 的 Prefix 扫描所有 mod 程序集里带 [CustomEnum] 的静态字段，
/// 用「根命名空间大写 + '-' + 字段名大写」生成稳定键（本类 -> SICHAR-GROWTH / SICHAR-HUAWU），
/// 把生成的 CardKeyword 写回字段并登记进 CustomKeywords.KeywordIDs：
///   - 卡面关键词行：AutoKeywordText 补丁把 AdditionalBeforeKeywords 插进描述前部；
///   - 悬停说明：HoverTipFactory.FromKeyword 补丁走 GetTitle/GetDescription；
/// 所以本地化只需在 card_keywords 表提供 &lt;Key&gt;.title / &lt;Key&gt;.description。
/// 卡面顺序由字段名排序决定（Growth &lt; Huawu），呈现为「成长。化物。」。
/// </summary>
public static class SiKeywords
{
    /// <summary>成长：这张牌会随对局永久变强（跨战斗写档）。</summary>
    [CustomEnum("GROWTH")]
    [KeywordProperties(AutoKeywordPosition.Before, richKeyword: true)]
    public static CardKeyword Growth;

    /// <summary>化物：受祀点化而成的存在，以能力牌形态附着在持有者身上。</summary>
    [CustomEnum("HUAWU")]
    [KeywordProperties(AutoKeywordPosition.Before, richKeyword: true)]
    public static CardKeyword Huawu;

    /// <summary>墨痕：可叠加的负面状态。祀的攻击牌命中带墨痕的敌人时，消耗 1 层、额外造成 4 点伤害。</summary>
    /// <summary>墨水：消耗墨痕时积累，满 5 层结算。</summary>
    [CustomEnum("INKPOOL")]
    [KeywordProperties(AutoKeywordPosition.Before, richKeyword: true)]
    public static CardKeyword InkPool;

    /// <summary>融合：把多张化物牌合成一张。</summary>
    [CustomEnum("COOPFUSE")]
    [KeywordProperties(AutoKeywordPosition.Before, richKeyword: true)]
    public static CardKeyword CoopFuse;

    [CustomEnum("INKMARK")]
    [KeywordProperties(AutoKeywordPosition.None, richKeyword: true)]   // 不在描述开头渲染词条，悬停说明仍在
    public static CardKeyword InkMark;
}

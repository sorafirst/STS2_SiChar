using System.Text;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>
/// Shared base for every Si card. Two things every card used to repeat by hand live here:
/// the portrait path, and the pool-registration flags.
/// </summary>
public abstract class SiCardModel : CustomCardModel
{
    /// Must match the mod id lower-cased: the game prefixes every mod model id with "&lt;MODID&gt;-",
    /// so card entry `SICHAR-SI_STRIKE` resolves to the file `sichar-si_strike.png`.
    private const string ModIdPrefix = "sichar-";

    /// Portrait directory must be the card pool's Title, lower-cased ("si"), per AtlasResourceLoader.
    private const string PortraitDir = "res://images/packed/card_portraits/si/";

    /// showInCardLibrary: the compendium entry is what players browse, keep it.
    /// autoAdd: false — SiCardPool.GenerateAllCards() lists every card explicitly, so the
    /// CustomContentDictionary auto-registration would register them twice.
    protected SiCardModel(int baseCost, CardType type, CardRarity rarity, TargetType target)
        : base(baseCost, type, rarity, target, showInCardLibrary: true, autoAdd: false)
    {
    }

    /// <summary>不出现在卡牌百科里的卡（只在对局内生成的衍生牌，例如融合体）。</summary>
    protected SiCardModel(int baseCost, CardType type, CardRarity rarity, TargetType target, bool showInCardLibrary)
        : base(baseCost, type, rarity, target, showInCardLibrary: showInCardLibrary, autoAdd: false)
    {
    }

    /// Built from the class name rather than Id: the portrait can be requested while the model
    /// is still under construction, before Id has been assigned.
    public override string CustomPortraitPath => PortraitDir + ModIdPrefix + SnakeCase(GetType().Name) + ".png";

    /// CamelCase -> lower_snake, matching the game's ModelId slug so `SiStrike` finds `si_strike`.
    private static string SnakeCase(string name)
    {
        var sb = new StringBuilder(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (!char.IsUpper(c))
            {
                sb.Append(c);
                continue;
            }

            var boundary = i > 0
                && (!char.IsUpper(name[i - 1]) || (i + 1 < name.Length && !char.IsUpper(name[i + 1])));
            if (boundary) sb.Append('_');
            sb.Append(char.ToLowerInvariant(c));
        }

        return sb.ToString();
    }
}

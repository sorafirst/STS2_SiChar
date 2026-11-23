using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 巨兽之力：1 费 / 稀有 / 能力 / 自身。
/// 对四大化物（行度 / 存禄 / 解燥 / 用奇）逐一结算：
///   · 已在场上 —— 它自己 +2 层（升级 +3），并叠加自己的 3 阶红利；
///   · 不在场上 —— 直接让它上场，按它自己的阶位层数登场（1 阶 0 层、2 阶 1 层、3 阶 2 层）。
/// 所以它既是加速件也是铺场件：空场时等于一次把缺的化物补齐，而不是"打出空气"。
/// 例：解燥 2 层、存禄 1 层，打出后 → 解燥 4 层、存禄 3 层、行度与用奇各以上场状态出现。
/// </summary>
public sealed class SiBehemothMight : SiCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 2m),
    };

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[] { SiMinionCard.KeywordTip() };

    public SiBehemothMight() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int baseStacks = DynamicVars["Stacks"].IntValue;

        await Settle<SiCadence, SiCadencePower>(choiceContext, baseStacks);
        await Settle<SiStratagem, SiStratagemPower>(choiceContext, baseStacks);
        await Settle<SiQuench, SiQuenchPower>(choiceContext, baseStacks);
        await Settle<SiFortune, SiFortunePower>(choiceContext, baseStacks);

        await PowerCmd.Apply<SiBehemothMightPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    /// <summary>单个化物的结算：在场就加层，不在场就以自己的阶位层数登场。</summary>
    private async Task Settle<TCard, TPower>(PlayerChoiceContext choiceContext, int baseStacks)
        where TCard : SiMinionCard
        where TPower : SiMinionPower
    {
        if (Owner?.Creature == null)
        {
            return;
        }

        TPower existing = Owner.Creature.GetPower<TPower>();
        if (existing != null)
        {
            existing.AddStacks(existing.WithBonus(baseStacks));
            return;
        }

        // 阶位取牌组里那张同名化物的进度；没有这张牌（被移除 / 衍生）时按 1 阶处理。
        int tier = Owner.Deck.Cards.OfType<TCard>().FirstOrDefault()?.Tier ?? 1;

        // Amount 不能传 0：引擎在 amount == 0 时直接 return，能力不会进状态栏。
        TPower created = await PowerCmd.Apply<TPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (created == null)
        {
            return;
        }

        created.SeedStacks(SiMinionCard.InitialStacksForTier(tier), 0, SiMinionCard.AcceleratorBonusForTier(tier));
        SiMinionRegistry.Register(Owner, created);
    }

    protected override void OnUpgrade() => DynamicVars["Stacks"].UpgradeValueBy(1m);
}


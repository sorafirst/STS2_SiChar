using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 夯土：4 费 / 罕见 / 技能 / 自身。
/// 获得 15（18）点格挡；本场战斗中每消耗过 1 张息壤，这张牌的费用就 -1（最低 0）。
/// 机制轴是「燃料换费用」：整套卡里只有这张把消耗掉的息壤折算成能量折扣，
/// 而且是按本场战斗累计的 —— 不是本回合纯度判定，打了攻击牌也不会漏掉这 15 点。
/// 判定挂在 AbstractModel.AfterCardExhausted 上：息壤被封印当材料消耗时同样计数。
/// </summary>
public sealed class SiRammedEarth : SiCardModel
{
    public SiRammedEarth() : base(4, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new BlockVar(15m, ValueProp.Move)
    };

    /// <summary>本场已消耗的息壤数，用于描金判断。</summary>
    private int FuelConsumedThisCombat
    {
        get
        {
            if (CombatState == null)
            {
                return 0;
            }

            // CombatManager.Instance.History 是一场战斗内的历史，数它即等于数本场。
            return CombatManager.Instance.History.Entries
                .OfType<CardExhaustedEntry>()
                .Count(e => SiFuel.IsFuel(e.Card) && e.Card.Owner == Owner);
        }
    }

    /// <summary>已经靠燃料把费用压到 0 时描金。</summary>
    protected override bool ShouldGlowGoldInternal => EnergyCost.GetWithModifiers(CostModifiers.Local) == 0;

    public override Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (Owner != null && SiFuel.IsFuel(card) && card.Owner == Owner)
        {
            EnergyCost.AddThisCombat(-1);
        }

        return Task.CompletedTask;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}

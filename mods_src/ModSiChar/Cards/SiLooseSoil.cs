using System;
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
/// 浮土：1 费 / 普通 / 攻击 / 任意敌人，虚无。
/// 造成 9（12）点伤害；本回合弃过牌则额外造成 4 点伤害。
/// 虚无 + 弃牌联动：留着不打会自己消失，所以要么早打，要么先弃一张换满额。
/// 条件满足时手牌发金光（同本家 Sly/Clash 的 ShouldGlowGoldInternal 通道）。
/// </summary>
public sealed class SiLooseSoil : SiCardModel
{
    private const decimal DiscardBonus = 4m;

    public SiLooseSoil() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Ethereal
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(10m, ValueProp.Move),
        new IntVar("DiscardBonus", DiscardBonus)
    };

    /// <summary>本回合是否已弃过牌。手牌高亮与结算共用同一个判定。</summary>
    private bool DrewThisTurn
    {
        get
        {
            CombatManager? manager = CombatManager.Instance;
            ICombatState? state = CombatState;
            if (manager == null || state == null || Owner?.Creature == null)
            {
                return false;
            }
            return manager.History.Entries
                .OfType<CardDrawnEntry>()
                .Any(e => e.Actor == Owner.Creature && e.HappenedThisTurn(state) && !e.FromHandDraw);   // 只算额外抽牌，不含回合开始的自动抽牌
        }
    }

    // 条件已满足（额外 4 点会生效）时，手牌发光提示，和奇巧牌丢弃时同一套金光通道。
    protected override bool ShouldGlowGoldInternal => DrewThisTurn;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (DrewThisTurn)
        {
            await CreatureCmd.Damage(
                choiceContext, cardPlay.Target, DynamicVars["DiscardBonus"].BaseValue,
                ValueProp.Move, this, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["DiscardBonus"].UpgradeValueBy(2m);   // 4 → 6
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 融合体基类：1 费 / 衍生 / 保留 / 化物牌 / 融合。
/// 主卡牌决定写意缩放方向，其余卡牌只贡献初始效果；描述顺序：伤害 → 格挡 → 抽牌 → 能量。
/// </summary>
public abstract class SiFusedBase : SiCardModel
{
    private int _draw;
    private int _block;
    private int _damage;
    private int _energy;

    protected SiFusedBase(CardType type) : base(1, type, CardRarity.Token,
        type == CardType.Attack ? TargetType.AnyEnemy : TargetType.Self,
        shouldShowInCardLibrary: false)   // 融合体只在对局内生成，百科里不展示
    {
    }

    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        new[] { SiChar.Keywords.SiKeywords.Huawu, SiChar.Keywords.SiKeywords.CoopFuse, CardKeyword.Retain };

    [SavedProperty] public string PrimaryKind { get; set; } = "";
    [SavedProperty] public int Draw { get => _draw; set => _draw = value; }
    [SavedProperty] public int Block { get => _block; set => _block = value; }
    [SavedProperty] public int Damage { get => _damage; set => _damage = value; }
    [SavedProperty] public int Energy { get => _energy; set => _energy = value; }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Draw", 0m),
        new IntVar("Block", 0m),
        new IntVar("Damage", 0m),
        new IntVar("Energy", 0m),
    };

    private static int Steps(CardModel card, decimal threshold)
    {
        try { return card.Owner == null ? 0 : (int)Math.Floor(SiWriteIntent.Of(card.Owner) / threshold); }
        catch { return 0; }
    }

    /// <summary>当前写意下的最终数值（主卡牌那一路吃缩放）。</summary>
    internal (int damage, int block, int draw, int energy) Totals()
    {
        // 只有「主卡牌」那一项吃写意成长，叠加来的牌只按初始值算。
        int damage = Damage, block = Block, draw = Draw, energy = Energy;
        switch (PrimaryKind)
        {
            case "cadence": draw += Steps(this, 15m); break;
            case "fortune": block += Steps(this, 5m); break;
            case "stratagem": damage += Steps(this, 3m); break;
            case "quench": energy += Steps(this, 20m); break;
        }

        return (damage, block, draw, energy);
    }

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        (int damage, int block, int draw, int energy) = Totals();

        System.Text.StringBuilder sb = new();
        if (damage > 0) sb.Append("造成").Append(damage).Append("点伤害。\n");
        if (block > 0) sb.Append("获得").Append(block).Append("点[gold]格挡[/gold]。\n");
        if (draw > 0) sb.Append("抽").Append(draw).Append("张牌。\n");
        if (energy > 0) sb.Append("获得").Append(energy).Append("点[gold]能量[/gold]。\n");
        description.Add("Body", sb.ToString().TrimEnd('\n'));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        (int damage, int block, int draw, int energy) = Totals();

        if (energy > 0) await PlayerCmd.GainEnergy(energy, Owner);
        if (draw > 0) await CardPileCmd.Draw(choiceContext, draw, Owner);
        if (block > 0) await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay);

        if (damage > 0)
        {
            Creature? target = cardPlay.Target;
            if (target == null)
            {
                List<Creature> enemies = CombatState?.HittableEnemies?.ToList() ?? new List<Creature>();
                target = enemies.Count > 0 ? Owner.RunState.Rng.CombatTargets.NextItem(enemies) : null;
            }

            if (target != null)
            {
                await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(target)
                    .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
            }
        }
    }
}

// ---- 技能版（不含用奇） ----
public sealed class SiCadenceFused : SiFusedBase { public SiCadenceFused() : base(CardType.Skill) { } }
public sealed class SiFortuneFused : SiFusedBase { public SiFortuneFused() : base(CardType.Skill) { } }
public sealed class SiQuenchFused : SiFusedBase { public SiQuenchFused() : base(CardType.Skill) { } }
public sealed class SiStratagemFused : SiFusedBase { public SiStratagemFused() : base(CardType.Skill) { } }

// ---- 攻击版（融合里含用奇） ----
public sealed class SiCadenceFusedAttack : SiFusedBase { public SiCadenceFusedAttack() : base(CardType.Attack) { } }
public sealed class SiFortuneFusedAttack : SiFusedBase { public SiFortuneFusedAttack() : base(CardType.Attack) { } }
public sealed class SiQuenchFusedAttack : SiFusedBase { public SiQuenchFusedAttack() : base(CardType.Attack) { } }
public sealed class SiStratagemFusedAttack : SiFusedBase { public SiStratagemFusedAttack() : base(CardType.Attack) { } }

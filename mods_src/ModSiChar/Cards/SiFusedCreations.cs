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
/// 融合体基类：1 费 / 衍生 / 技能 / 保留 / 化物牌 / 融合。
/// 主卡牌决定写意缩放方向，其余卡牌只贡献初始效果，全部叠加到这张牌上。
/// </summary>
public abstract class SiFusedBase : SiCardModel
{
    private int _draw;
    private int _block;
    private int _damage;
    private int _energy;

    protected SiFusedBase() : base(1, CardType.Skill, CardRarity.Token, TargetType.Self) { }

    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        new[] { SiChar.Keywords.SiKeywords.Huawu, SiChar.Keywords.SiKeywords.CoopFuse, CardKeyword.Retain };

    [SavedProperty]
    public string PrimaryKind { get; set; } = "";

    [SavedProperty]
    public int Draw { get => _draw; set { _draw = value; Sync("Draw", value); } }

    [SavedProperty]
    public int Block { get => _block; set { _block = value; Sync("Block", value); } }

    [SavedProperty]
    public int Damage { get => _damage; set { _damage = value; Sync("Damage", value); } }

    [SavedProperty]
    public int Energy { get => _energy; set { _energy = value; Sync("Energy", value); } }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Draw", _draw),
        new IntVar("Block", _block),
        new IntVar("Damage", _damage),
        new IntVar("Energy", _energy),
    };

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        System.Text.StringBuilder sb = new();
        if (Energy > 0) sb.Append("获得").Append(Energy).Append("点[gold]能量[/gold]。\n");
        if (Draw > 0) sb.Append("抽").Append(Draw).Append("张牌。\n");
        if (Block > 0) sb.Append("获得").Append(Block).Append("点[gold]格挡[/gold]。\n");
        if (Damage > 0) sb.Append("造成").Append(Damage).Append("点伤害。\n");
        description.Add("Body", sb.ToString().TrimEnd('\n'));
    }

    private void Sync(string name, int value)
    {
        try
        {
            if (DynamicVars != null && DynamicVars.ContainsKey(name))
            {
                DynamicVars[name].BaseValue = value;
            }
        }
        catch
        {
        }
    }

    private static int Steps(CardModel card, decimal threshold)
    {
        try { return card.Owner == null ? 0 : (int)Math.Floor(SiWriteIntent.Of(card.Owner) / threshold); }
        catch { return 0; }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int draw = Draw, block = Block, damage = Damage, energy = Energy;

        switch (PrimaryKind)
        {
            case "cadence": draw += Steps(this, 15m); break;
            case "fortune": block += Steps(this, 5m); break;
            case "stratagem": damage += Steps(this, 3m); break;
            case "quench": energy += Steps(this, 20m); break;
        }

        if (energy > 0) await PlayerCmd.GainEnergy(energy, Owner);
        if (draw > 0) await CardPileCmd.Draw(choiceContext, draw, Owner);
        if (block > 0) await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay);

        if (damage > 0)
        {
            List<Creature> enemies = CombatState?.HittableEnemies?.ToList() ?? new List<Creature>();
            Creature? target = enemies.Count > 0 ? Owner.RunState.Rng.CombatTargets.NextItem(enemies) : null;
            if (target != null)
            {
                await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(target)
                    .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
            }
        }
    }
}

public sealed class SiCadenceFused : SiFusedBase { }
public sealed class SiFortuneFused : SiFusedBase { }
public sealed class SiQuenchFused : SiFusedBase { }
public sealed class SiStratagemFused : SiFusedBase { }

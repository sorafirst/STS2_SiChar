using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Runs.History;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 一笔勾销：3 费 / 稀有 / 攻击 / 消耗 / 单体。
/// 基础 12 伤，之后每场战斗按「本场损失的生命值 × 1（升级 2）」永久加伤，
/// 结构照搬本家 TheScythe：两个 [SavedProperty] 存进存档，DeckVersion 同步加，
/// 所以牌组里的同一张牌也会跟着长，退出重进不清零。
/// 「本场」口径 = RunState.CurrentMapPointHistoryEntry.DamageTaken，
/// 每进一场战斗就重置，因此不会把拿牌之前的失血算进来。
/// </summary>
public sealed class SiStrokeOut : SiCardModel
{
    private const string IncreaseKey = "Increase";

    private const int BaseDamage = 12;

    private int _currentDamage = BaseDamage;

    private int _increasedDamage;

    public SiStrokeOut() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    [SavedProperty]
    public int CurrentDamage
    {
        get => _currentDamage;
        set
        {
            AssertMutable();
            _currentDamage = value;
            DynamicVars.Damage.BaseValue = _currentDamage;
        }
    }

    [SavedProperty]
    public int IncreasedDamage
    {
        get => _increasedDamage;
        set
        {
            AssertMutable();
            _increasedDamage = value;
        }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(CurrentDamage, ValueProp.Move),
        new IntVar(IncreaseKey, 1m),
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        int gained = CombatHpLost() * DynamicVars[IncreaseKey].IntValue;
        if (gained <= 0)
        {
            return;
        }

        BuffFromPlay(gained);
        (DeckVersion as SiStrokeOut)?.BuffFromPlay(gained);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[IncreaseKey].UpgradeValueBy(1m); // 每点失血 1 → 2
    }

    protected override void AfterDowngraded()
    {
        UpdateDamage();
    }

    /// <summary>本场战斗已损失的生命值；取不到局势（卡牌库预览）时为 0。</summary>
    private int CombatHpLost()
    {
        // Owner / CombatState 这类 getter 在 canonical 模型上会抛 CanonicalModelException，
        // 卡牌库渲染描述时也会走到这里，所以整段都包在 try 里。
        try
        {
            Player? owner = Owner;
            MapPointHistoryEntry? entry = owner?.RunState.CurrentMapPointHistoryEntry;
            if (owner == null || entry == null)
            {
                return 0;
            }

            return Math.Max(0, entry.GetEntry(owner.NetId).DamageTaken);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private void BuffFromPlay(int extraDamage)
    {
        IncreasedDamage += extraDamage;
        UpdateDamage();
    }

    private void UpdateDamage()
    {
        CurrentDamage = BaseDamage + IncreasedDamage;
    }
}

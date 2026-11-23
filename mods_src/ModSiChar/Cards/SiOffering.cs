#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 献祭：1 费 / 罕见 / 攻击 / 全体。
/// 引爆场上「层数最少」的那个化物（整个能力被移除），对敌方全体造成 12（升级 16）点伤害，
/// 并各施加 3 层易伤。
///
/// 代价是整张化物而不是层数：化物要靠出牌养起来，砍掉一个等于赔掉一次铺设，
/// 所以它的单价能压到 1 费 12 点全体伤害 —— 这是全池唯一「拆自己的场换一次爆发」的牌。
/// 挑目标时按 TotalStacks 升序、同类按类名稳定排序，避免同层数时每次点哪张不确定。
/// 顺序：先移除能力（音效/图标即时消失），再结算伤害，最后落易伤 ——
/// 因此这一击不吃自己刚上的易伤，与 排山 的「先伤害后落笔」同一套时序。
/// </summary>
public sealed class SiOffering : SiCardModel
{
    public SiOffering() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new[]
    {
        SiMinionCard.KeywordTip(),
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(12m, ValueProp.Move),
        new PowerVar<VulnerablePower>(3m),
    };

    /// <summary>场上没有化物时变灰。</summary>
    protected override bool IsPlayable => Owner == null || SiMinionRegistry.All(Owner).Count > 0;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        SiMinionPower? victim = SiMinionRegistry.All(Owner)
            .OrderBy(p => p.TotalStacks)
            .ThenBy(p => p.GetType().Name, StringComparer.Ordinal)
            .FirstOrDefault();

        if (victim == null)
        {
            return;
        }

        await PowerCmd.Remove(victim);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        Creature[] enemies = (Owner?.Creature?.CombatState?.HittableEnemies ?? Array.Empty<Creature>()).ToArray();
        foreach (Creature enemy in enemies)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext, enemy, DynamicVars["VulnerablePower"].BaseValue, Owner!.Creature, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4m);
}

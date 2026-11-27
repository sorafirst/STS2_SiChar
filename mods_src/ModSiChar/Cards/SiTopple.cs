#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SiChar.Keywords;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>
/// 排山：2 费 / 罕见 / 攻击 / 全体。对所有敌人造成 13（升级 16）点伤害，并各施加 3 层墨痕。
///
/// 先伤害、后落笔（与 引锋 同序），因此这一击不吃自己刚上的墨痕。
/// 全池唯一的「AoE + 多目标施加」：配合 浓墨 每个敌人各 +1 层，
/// 配合 拓印 可以先把主目标堆高再扩散。
/// 数值：2 费 AoE 白板约 13 伤，3 层墨痕按 4 点/层折算约 12 点潜在伤害，
/// 已越过罕见档上沿 —— 定位是「一次铺满全场的起爆点」，不是日常输出牌。
/// </summary>
public sealed class SiTopple : SiCardModel
{
    public SiTopple() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { SiKeywords.InkMark };

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new DamageVar(13m, ValueProp.Move),
        new PowerVar<SiInkMarkPower>("InkMark", 3m)
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        Creature[] enemies = (Owner?.Creature?.CombatState?.HittableEnemies ?? Array.Empty<Creature>()).ToArray();
        foreach (Creature enemy in enemies)
        {
            await SiInk.Apply(choiceContext, enemy, DynamicVars["InkMark"].BaseValue, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

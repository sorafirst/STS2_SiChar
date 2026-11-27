using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace SiChar.Cards;

/// <summary>
/// 宏桥：1 费稀有技能，8（升级 11）点格挡；如果本回合消耗过息壤，再给一次。
/// 「本回合是否消耗过息壤」不自己记状态 —— 读战斗历史里的 CardExhaustedEntry，
/// 和原版 EvilEye（邪眼）完全同一套写法：Entries.OfType&lt;CardExhaustedEntry&gt;()
/// .Any(e =&gt; e.HappenedThisTurn(CombatState) &amp;&amp; e.Actor == Owner.Creature &amp;&amp; SiFuel.IsFuel(e.Card))。
/// 好处是它按"历史事实"判定，封印吃掉息壤、息壤爆发烧掉息壤、息壤自己打出去，
/// 三种消耗都算，且回合结束自动失效，不需要任何清理逻辑。
/// </summary>
public sealed class SiGrandBridge : SiCardModel
{
    public SiGrandBridge() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new BlockVar(7m, ValueProp.Move)
    };

    /// <summary>条件成立时卡面发光（和邪眼一致），让玩家一眼看出"现在打能翻倍"。</summary>
    protected override bool ShouldGlowGoldInternal => WasXirangExhaustedThisTurn;

    private bool WasXirangExhaustedThisTurn
    {
        get
        {
            // 卡牌库 / 奖励预览阶段 Owner、CombatState 都为空，直接返回 false 避免空引用。
            if (Owner == null || CombatState == null)
            {
                return false;
            }

            return CombatManager.Instance.History.Entries
                .OfType<CardExhaustedEntry>()
                .Any(e => e.HappenedThisTurn(CombatState) && e.Actor == Owner.Creature && SiFuel.IsFuel(e.Card));
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 两次独立结算，所以力量/敏捷类的加成都按两次算，和原版邪眼的行为一致。
        int times = WasXirangExhaustedThisTurn ? 2 : 1;
        for (int i = 0; i < times; i++)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);   // 7 → 9
}

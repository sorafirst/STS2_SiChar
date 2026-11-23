using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Powers;

/// <summary>
/// 永续：每次打出牌后，对随机一名敌人施加 Amount 层墨痕。
/// 施加统一走 SiInk.Apply（浓墨的 +1 判定只在卡牌自身施墨时生效，这里 source 传 null，
/// 避免能力触发二次吃浓墨加成）；随机目标用 RunState.Rng.CombatTargets，和战场其它随机效果同一条流。
/// </summary>
public sealed class SiPerpetualPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "res://SiChar/art/si_perpetual_icon.png";
    public override string CustomBigIconPath => "res://SiChar/art/si_perpetual_big.png";

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner?.Player == null || Amount <= 0m)
        {
            return;
        }

        CardModel? played = cardPlay.Card;
        if (played == null || played.Owner != Owner.Player)
        {
            return;
        }

        // 能力牌本体结算完才挂上能力；即便顺序变化，也不该让自己吃一次额度。
        if (played is SiPerpetual)
        {
            return;
        }

        ICombatState? combat = Owner.CombatState;
        IReadOnlyList<Creature> enemies = combat?.HittableEnemies;
        if (enemies == null || enemies.Count == 0)
        {
            return;
        }

        Creature target = Owner.Player.RunState.Rng.CombatTargets.NextItem(enemies);
        if (target == null)
        {
            return;
        }

        Flash();
        await SiInk.Apply(choiceContext, target, Amount, null);
    }
}

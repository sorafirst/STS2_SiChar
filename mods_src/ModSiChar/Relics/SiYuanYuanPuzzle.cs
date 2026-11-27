using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Relics;

/// <summary>
/// 缘缘庄拼图：稀有遗物。第三回合开始时把一张缘缘庄塞进手牌，并且这一回合打出它不要费。
/// 「免费」用 CardEnergyCost.SetThisTurnOrUntilPlayed(0)：只覆盖本回合，且一旦这张牌离手就失效 ——
/// 比改全局费用修饰干净，不会在下个回合继续免。
/// </summary>
public sealed class SiYuanYuanPuzzle : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override string PackedIconPath => "res://SiChar/art/si_relic_yuan_puzzle.png";

    protected override string PackedIconOutlinePath => "res://SiChar/art/si_relic_yuan_puzzle_outline.png";

    protected override string BigIconPath => "res://SiChar/art/si_relic_yuan_puzzle_big.png";

    public SiYuanYuanPuzzle() : base(false)
    {
    }


    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (Owner?.Creature == null || Owner.PlayerCombatState == null || !participants.Contains(Owner.Creature))
        {
            return;
        }

        if (Owner.PlayerCombatState.TurnNumber != 3)
        {
            return;
        }

        Flash();
        CardModel card = combatState.CreateCard<SiYuanYuan>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        card.EnergyCost.SetThisTurnOrUntilPlayed(0);
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SiChar.Cards;

/// <summary>化物牌相关的小工具：判定、候选、随机变化。</summary>
internal static class SiCreaUtil
{
    internal static bool IsCrea(CardModel? card)
    {
        return card is SiCadence or SiFortune or SiQuench or SiStratagem;
    }

    /// <summary>4 种化物的候选实例（用于选牌界面）。</summary>
    internal static IReadOnlyList<CardModel> Candidates(Player owner)
    {
        MegaCrit.Sts2.Core.Combat.ICombatState combat = owner.Creature.CombatState!;
        return new List<CardModel>
        {
            combat.CreateCard<SiCadence>(owner),
            combat.CreateCard<SiFortune>(owner),
            combat.CreateCard<SiQuench>(owner),
            combat.CreateCard<SiStratagem>(owner),
        };
    }

    /// <summary>把一张牌变成随机的化物牌（用 CombatCardGeneration 保证联机一致）。</summary>
    internal static async Task TransformToRandomCrea(Player owner, CardModel card)
    {
        int index = owner.RunState.Rng.CombatCardGeneration.NextInt(0, 4);
        switch (index)
        {
            case 0:
                await CardCmd.TransformTo<SiCadence>(card);
                break;
            case 1:
                await CardCmd.TransformTo<SiFortune>(card);
                break;
            case 2:
                await CardCmd.TransformTo<SiQuench>(card);
                break;
            default:
                await CardCmd.TransformTo<SiStratagem>(card);
                break;
        }
    }
}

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
            // 暂时只提供攻/防两种（解燥/行度停用获取，类保留）。
            combat.CreateCard<SiFortune>(owner),
            combat.CreateCard<SiStratagem>(owner),
        };
    }

    /// <summary>把一张牌变成随机的化物牌（用 CombatCardGeneration 保证联机一致）。</summary>
    internal static async Task TransformToRandomCrea(Player owner, CardModel card)
    {
        // 暂时只随机出「存禄 / 用奇」两种（解燥、行度停用获取）。
        int index = owner.RunState.Rng.CombatCardGeneration.NextInt(0, 2);
        if (index == 0)
        {
            await CardCmd.TransformTo<SiFortune>(card);
        }
        else
        {
            await CardCmd.TransformTo<SiStratagem>(card);
        }
    }
}

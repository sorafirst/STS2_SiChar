using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace SiChar.Patches;

/// <summary>
/// 达弗（Darv）的古物「蒙尘典籍」会从角色卡池里抽一张 Ancient 卡。
/// 祀的池子暂时没有 Ancient 稀有度：DustyTome.SetupForPlayer 里
/// player.PlayerRng.Rewards.NextItem(items) 对空集合返回 null，紧接着 .Id 抛 NullReferenceException，
/// 异常冒泡到 AncientEventModel.SetInitialEventState -> GenerateInitialOptions，
/// 事件起不来 —— 表现就是对话框说完话、选项区永远是空的，整局卡死。
/// 这里只在本角色池「没有 Ancient 卡」时接管：退化成一张 Rare 卡（进库时自动升级）；
/// 池子补上 Ancient 卡后 Prefix 返回 true，原逻辑照旧。
/// </summary>
[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.SetupForPlayer))]
public static class SiDustyTomePatch
{
    private static readonly List<CardModel> Scratch = new();

    private static bool Prefix(DustyTome __instance, Player player)
    {
        if (__instance == null || player?.Character?.CardPool == null)
        {
            return true;
        }

        IEnumerable<CardModel> unlocked = player.Character.CardPool
            .GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint);

        Scratch.Clear();
        bool hasAncient = false;
        foreach (CardModel card in unlocked)
        {
            if (card.Rarity == CardRarity.Ancient && !ArchaicTooth.TranscendenceCards.Contains(card))
            {
                hasAncient = true;
                break;
            }

            if (card.Rarity == CardRarity.Rare)
            {
                Scratch.Add(card);
            }
        }

        if (hasAncient)
        {
            return true;
        }

        CardModel fallback = player.PlayerRng.Rewards.NextItem(Scratch);
        if (fallback == null)
        {
            // 池子里连 Rare 都没有才会走到这里；跳过原方法，宁可拿不到卡也不要抛异常锁死事件。
            return false;
        }

        __instance.AncientCard = fallback.Id;
        return false;
    }
}

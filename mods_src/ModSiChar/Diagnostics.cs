#if DEBUG
using System;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;
using SiChar.Characters;

namespace SiChar;

/// <summary>
/// Temporary probe: ModelDb ids are only valid after InitIds, so hook its postfix.
/// </summary>
[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.InitIds))]
internal static class ModelDbProbe
{
    private static void Postfix()
    {
        try
        {
            var me = ModelDb.Character<SiCharacter>();
            Log.Info($"[SiChar] probe me id={me.Id} hp={me.StartingHp} deck={me.StartingDeck.Count()}");
            var card = ModelDb.Card<SiRest>();
            Log.Info($"[SiChar] probe card id={card.Id} portrait={card.PortraitPath}");

            var pool = new CardModel[]
            {
                ModelDb.Card<SiStrike>(), ModelDb.Card<SiDefend>(), ModelDb.Card<SiSeal>(),
                ModelDb.Card<SiFurnace>(), ModelDb.Card<SiRest>(), ModelDb.Card<SiBurst>(),
                ModelDb.Card<SiForbiddenZone>(), ModelDb.Card<SiGrandBridge>(), ModelDb.Card<SiDust>(),
                ModelDb.Card<SiAbyssWalk>(), ModelDb.Card<SiUnfading>(), ModelDb.Card<SiXirangForge>(),
                ModelDb.Card<SiCleanseNode>(), ModelDb.Card<SiBeastHeart>(), ModelDb.Card<SiCollapse>(), ModelDb.Card<SiPivot>(), ModelDb.Card<SiMirror>(), ModelDb.Card<SiDragon>(), ModelDb.Card<SiQuell>(), ModelDb.Card<SiFortune>(), ModelDb.Card<SiStratagem>(), ModelDb.Card<SiXirang>(), ModelDb.Card<SiInkSurge>(), ModelDb.Card<SiInkArray>(), ModelDb.Card<SiSoilPour>()
            };
            Log.Info($"[SiChar] probe pool ids={pool.Length} rarities :: " +
                string.Join(", ", pool.GroupBy(c => c.Rarity).OrderBy(g => g.Key).Select(g => $"{g.Key}={g.Count()}")));
            Log.Info($"[SiChar] probe reward coverage :: " +
                $"common={pool.Any(c => c.Rarity == CardRarity.Common)} " +
                $"uncommon={pool.Any(c => c.Rarity == CardRarity.Uncommon)} " +
                $"rare={pool.Any(c => c.Rarity == CardRarity.Rare)}");

            var relic = ModelDb.Relic<SiChar.Relics.SiShuRang>();
            Log.Info($"[SiChar] probe relic id={relic.Id} rarity={relic.Rarity}");

            // 欧罗巴斯之触要靠 ModelDb 认到扩容Ⅱ型，否则 GetUpgradeReplacement 会在事件里抛 ModelNotFoundException。
            var mk2 = ModelDb.Relic<SiChar.Relics.SiShuRangMk2>();
            Log.Info($"[SiChar] probe relic mk2 id={mk2.Id} rarity={mk2.Rarity} icon={mk2.IconPath} upgrade={relic.GetUpgradeReplacement()?.Id}");

            ProbeAssets(me);
        }
        catch (Exception e)
        {
            Log.Info($"[SiChar] probe failed: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void ProbeAssets(SiCharacter me)
    {
        Log.Info($"[SiChar] probe paths :: selectBg={me.CustomCharacterSelectBg} counter={me.CustomEnergyCounterPath} icon={me.CustomCharacterSelectIconPath}");

        string[] paths =
        {
            "res://SiChar/art/si_select_bg.jpg",
            "res://images/ui/top_panel/character_icon_sichar-si_character.png",
            "res://images/ui/top_panel/character_icon_sichar-si_character_outline.png"
        };
        foreach (var p in paths)
        {
            try
            {
                var tex = Godot.ResourceLoader.Load<Godot.Texture2D>(p);
                Log.Info($"[SiChar] probe asset {p} -> exists={Godot.ResourceLoader.Exists(p)} size={(tex is null ? "null" : tex.GetWidth() + "x" + tex.GetHeight())}");
            }
            catch (Exception e)
            {
                Log.Info($"[SiChar] probe asset {p} -> exists={Godot.ResourceLoader.Exists(p)} load-threw={e.GetType().Name}");
            }
        }

        var t = me.GetType();
        while (t is not null && t.Name != "CharacterModel") t = t.BaseType;
        string[] names = { "IconTexturePath", "IconOutlineTexturePath", "IconPath" };
        foreach (var name in names)
        {
            var prop = t?.GetProperty(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (prop is null)
            {
                Log.Info($"[SiChar] probe reflect {name} :: <no such property>");
                continue;
            }
            var val = prop.GetValue(me) as string;
            Log.Info($"[SiChar] probe reflect {name} = {val} exists={Godot.ResourceLoader.Exists(val)}");
        }
    }
}
#endif

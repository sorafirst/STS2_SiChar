using System.Collections.Generic;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;
using SiChar.Pools;
using SiChar.Relics;

namespace SiChar.Characters;

public sealed class SiCharacter : PlaceholderCharacterModel
{
    public override string CustomCharacterSelectIconPath => "res://SiChar/art/si_icon.png";

    // BaseLib converts these scenes itself (NEnergyCounterFactory / scene path), so we only supply the paths.
    public override string CustomEnergyCounterPath => "res://SiChar/scenes/energy_counter.tscn";

    public override string CustomCharacterSelectBg => "res://SiChar/scenes/char_select_bg.tscn";

    // HUD avatar (top-left during a run) is CharacterModel.Icon -> a SCENE at
    // ui/character_icons/<entry>_icon.tscn, NOT the select-screen png.
    protected override string IconPath => "res://scenes/ui/character_icons/sichar-si_character_icon.tscn";

    // Combat visuals: our own scene (Node2D + SpineSprite), which BaseLib converts to NCreatureVisuals.
    public override string CustomVisualPath => "res://SiChar/scenes/si_character_sprite.tscn";

    // Shop portrait: BaseLib auto-converts this scene into NMerchantCharacter,
    // and MerchantSpriteReadyPatch keeps vanilla Spine-only _Ready out of the way.
    public override string CustomMerchantAnimPath => "res://SiChar/scenes/si_merchant_character.tscn";


    // Still a necrobinder placeholder everywhere else (rest site / merchant / select art).
    public override string PlaceholderID => "necrobinder";

    public override Color NameColor => new Color("4FD1B0");

    // Colour of the digit outline on the energy orb; matches the moss palette so white numbers stay legible.
    public override Color EnergyLabelOutlineColor => new Color("12463C");

    // Texture pair for the HUD / compendium avatar. IconPath (the scene above) drives the in-run top bar;
    // these two cover the places that ask for a plain texture.
    public override string CustomIconTexturePath => "res://images/ui/top_panel/character_icon_sichar-si_character.png";
    public override string CustomIconOutlineTexturePath => "res://images/ui/top_panel/character_icon_sichar-si_character_outline.png";
    public override string CustomCharacterSelectLockedIconPath => "res://SiChar/art/si_icon.png";

    // 49x64 marker drawn on the map screen for this run.
    public override string CustomMapMarkerPath => "res://images/packed/map/icons/map_marker_sichar-si_character.png";

    // Vanilla characters all reuse wipe_ironclad; without this the default is wipe_<entry>, an event that does not exist.
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";
    public override string CharacterSelectSfx => "event:/sfx/ui/clicks";
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override Color MapDrawingColor => new Color("4FD1B0");
    public override Color DialogueColor => new Color("1E6E5C");

    // Multiplayer pointing lines use these two; leaving them unset gives the vanilla off-white.
    public override Color RemoteTargetingLineColor => new Color("4FD1B0");
    public override Color RemoteTargetingLineOutline => new Color("12463C");

    // Time between the attack/cast animation starting and the effect resolving.
    public override float AttackAnimDelay => 0.15f;
    public override float CastAnimDelay => 0.25f;

    protected override CharacterModel UnlocksAfterRunAs => null;

    public override int StartingHp => 75;
    public override int StartingGold => 99;

    public override CardPoolModel CardPool => ModelDb.CardPool<SiCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<SiRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<SiPotionPool>();

    public override IEnumerable<CardModel> StartingDeck => new List<CardModel>
    {
        ModelDb.Card<SiStrike>(), ModelDb.Card<SiStrike>(),
        ModelDb.Card<SiStrike>(), ModelDb.Card<SiStrike>(),
        ModelDb.Card<SiDefend>(), ModelDb.Card<SiDefend>(),
        ModelDb.Card<SiDefend>(), ModelDb.Card<SiDefend>(),
        // 息壤体系起手：封印（消耗息壤的减益）+ 天有洪炉（唯一产出口）。
        // 配合遗物「枢壤仪」每场开局 +1 息壤，保证第一回合抽到封印也能打出。
        ModelDb.Card<SiSeal>(),
        ModelDb.Card<SiFurnace>()
    };

    public override IReadOnlyList<RelicModel> StartingRelics => new List<RelicModel>
    {
        ModelDb.Relic<SiShuRang>()
    };
}

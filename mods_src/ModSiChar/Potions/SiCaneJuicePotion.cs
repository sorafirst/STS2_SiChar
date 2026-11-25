using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SiChar.Powers;

namespace SiChar.Potions;

/// <summary>瓶装脆蔗汁：普通药水。获得 10 层写意。</summary>
public sealed class SiCaneJuicePotion : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    public SiCaneJuicePotion() : base(false)
    {
    }

    public override string? CustomPackedImagePath => "res://SiChar/art/si_potion_cane_juice.png";
    public override string? CustomLargeImagePath => "res://SiChar/art/si_potion_cane_juice_big.png";

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new IntVar("Stacks", 10m),
    };

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        return SiWriteIntent.Add(choiceContext, Owner, DynamicVars["Stacks"].IntValue, null);
    }
}

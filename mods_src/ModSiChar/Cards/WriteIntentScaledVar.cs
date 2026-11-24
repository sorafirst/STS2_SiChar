using System;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>抽牌数按写意缩放（保留 CardsVar 的渲染，只是预览时刷新数值）。</summary>
internal sealed class WriteIntentCardsVar : CardsVar
{
    private readonly decimal _threshold;

    public WriteIntentCardsVar(int baseValue, decimal threshold) : base(baseValue)
    {
        _threshold = threshold;
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        try
        {
            decimal steps = card.Owner == null ? 0m : Math.Floor(SiWriteIntent.Of(card.Owner) / _threshold);
            BaseValue = 2m + steps;
        }
        catch
        {
            BaseValue = 2m;
        }
    }
}

/// <summary>能量按写意缩放（保留 EnergyVar 的能量图标渲染）。</summary>
internal sealed class WriteIntentEnergyVar : EnergyVar
{
    private readonly decimal _threshold;

    public WriteIntentEnergyVar(int baseValue, decimal threshold) : base(baseValue)
    {
        _threshold = threshold;
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        try
        {
            decimal steps = card.Owner == null ? 0m : Math.Floor(SiWriteIntent.Of(card.Owner) / _threshold);
            BaseValue = 2m + steps;
        }
        catch
        {
            BaseValue = 2m;
        }
    }
}

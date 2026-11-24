using System;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SiChar.Powers;

namespace SiChar.Cards;

/// <summary>写意缩放用的变量：预览时把 BaseValue 刷成「基础 + 每档 × floor(写意/阈值)」。</summary>
internal sealed class WriteIntentScaledVar : DynamicVar
{
    private readonly decimal _base;
    private readonly decimal _perStep;
    private readonly decimal _threshold;

    public WriteIntentScaledVar(string name, decimal baseValue, decimal perStep, decimal threshold) : base(name, baseValue)
    {
        _base = baseValue;
        _perStep = perStep;
        _threshold = threshold;
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        try
        {
            decimal steps = card.Owner == null ? 0m : Math.Floor(SiWriteIntent.Of(card.Owner) / _threshold);
            BaseValue = _base + steps * _perStep;
        }
        catch
        {
            BaseValue = _base;
        }
    }
}

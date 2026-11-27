using System;
using BaseLib.Patches.Localization;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using SiChar.Cards;

namespace SiChar.Descriptions;

/// <summary>
/// 把「化物」卡的卡面文字换成实时版本：BaseLib 已经把 <see cref="DescriptionOverrides.CustomizeDescription"/>
/// 转译进 CardModel.GetDescriptionForPile 的返回值里（transpiler 在 GetFormattedText 之后插入调用），
/// 所以这里改的是最终显示的字符串——关键词行（化物 / 成长）仍由引擎拼在描述之前，不受影响。
///
/// 为什么不用本地化的静态 description：那只能写成“层数≥6：改为…”这种条件堆叠，
/// 玩家要同时读五条才知道当前到底生效哪几条。实时版本只输出此刻成立的句子。
/// </summary>
internal static class SiDescriptionOverride
{
    private static bool _installed;

    internal static void Install()
    {
        if (_installed)
        {
            return;
        }

        _installed = true;
        DescriptionOverrides.CustomizeDescription += Customize;
    }

    private static void Customize(CardModel card, Creature target, ref string description)
    {
        if (card is not SiMinionCard minion)
        {
            return;
        }

        // 卡牌库 / 图鉴 / 预览都会走这里，任何一次抛异常都会让整格渲染失败（表现为空白卡）。
        // 描述是纯装饰，出错就退回本地化里的静态文本，绝不让它传染到界面。
        try
        {
            string live = minion.BuildLiveDescription();
            if (!string.IsNullOrEmpty(live))
            {
                description = live;
            }
        }
        catch (Exception)
        {
            // 保持原样
        }
    }
}

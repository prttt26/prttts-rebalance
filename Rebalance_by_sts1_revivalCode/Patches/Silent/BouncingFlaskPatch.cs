using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Rebalance_by_sts1_revival.Rebalance_by_sts1_revivalCode.Patches.Silent;

/// <summary>
/// 弹跳药瓶：罕见 → 普通。效果、升级与描述均沿用原版：
/// 2费，对随机敌人施加 3 层毒 3(4) 次。
/// </summary>
public static class BouncingFlaskPatch
{
    [HarmonyPatch(typeof(CardModel), "Rarity", MethodType.Getter)]
    private static class Rarity
    {
        [HarmonyPostfix]
        private static void Postfix(CardModel __instance, ref CardRarity __result)
        {
            if (__instance is BouncingFlask) __result = CardRarity.Common;
        }
    }
}

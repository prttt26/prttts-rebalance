using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Rebalance_by_sts1_revival.Rebalance_by_sts1_revivalCode.Patches.Necrobinder;

/// <summary>吞噬生命：基础每打出一张灵魂召唤2；升级仅获得固有。</summary>
public static class DevourLifePatch
{
    [HarmonyPatch(typeof(DevourLife), "CanonicalVars", MethodType.Getter)]
    private static class Vars
    {
        [HarmonyPostfix]
        private static void Postfix(ref IEnumerable<DynamicVar> __result) =>
            __result = [new PowerVar<DevourLifePower>(2m)];
    }

    [HarmonyPatch(typeof(DevourLife), "OnUpgrade")]
    private static class Upgrade
    {
        [HarmonyPrefix]
        private static bool Prefix(CardModel __instance)
        {
            AccessTools.Method(typeof(CardModel), "AddKeyword")
                .Invoke(__instance, [CardKeyword.Innate]);
            return false;
        }
    }
}

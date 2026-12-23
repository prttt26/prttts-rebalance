using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Monsters;

namespace Rebalance_by_sts1_revival.Rebalance_by_sts1_revivalCode.Patches.Necrobinder;

/// <summary>牺牲：保留原版格挡、费用和升级；成功杀死奥斯提后额外获得2能量。</summary>
public static class SacrificePatch
{
    [HarmonyPatch(typeof(Sacrifice), "CanonicalVars", MethodType.Getter)]
    private static class Vars
    {
        [HarmonyPostfix]
        private static void Postfix(ref IEnumerable<DynamicVar> __result) =>
            __result = __result.Append(new EnergyVar(2)).ToArray();
    }

    [HarmonyPatch(typeof(Sacrifice), "OnPlay")]
    private static class Play
    {
        [HarmonyPrefix]
        private static bool Prefix(CardModel __instance, CardPlay cardPlay, ref Task __result)
        {
            __result = OnPlay(__instance, cardPlay);
            return false;
        }

        private static async Task OnPlay(CardModel card, CardPlay cardPlay)
        {
            if (Osty.CheckMissingWithAnim(card.Owner)) return;

            var osty = card.Owner.Osty;
            if (osty is null) return;
            bool wasAlive = card.Owner.IsOstyAlive;
            decimal blockGain = card.DynamicVars.CalculatedBlock.Calculate(cardPlay.Target);
            await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);
            await CreatureCmd.Kill(osty);
            bool killedOsty = wasAlive && osty.IsDead;
            await CreatureCmd.GainBlock(card.Owner.Creature, blockGain, card.DynamicVars.CalculatedBlock.Props, cardPlay);
            if (killedOsty)
                await PlayerCmd.GainEnergy(card.DynamicVars.Energy.IntValue, card.Owner);
        }
    }

    [HarmonyPatch(typeof(ModelDb), "Init")]
    private static class Loc
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            var table = LocManager.Instance.GetTable("cards");
            if (AccessTools.Field(typeof(LocTable), "_translations").GetValue(table)
                is not Dictionary<string, string> translations) return;

            string key = ModelDb.Card<Sacrifice>().Id.Entry + ".description";
            if (!translations.TryGetValue(key, out string? description)) return;
            translations[key] = description + (LocManager.Instance.Language switch
            {
                "zhs" or "zht" or "zh" => "\n若成功杀死奥斯提，获得{Energy:energyIcons()}。",
                _ => "\nIf Osty was killed, gain {Energy:energyIcons()}.",
            });
        }
    }
}

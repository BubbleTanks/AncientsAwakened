using AncientsAwakened.AncientsAwakenedCode.Cards.Leshy;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;

namespace AncientsAwakened.AncientsAwakenedCode.Patches;

public class FutureOfPotionsPatch
{
    [HarmonyPatch(typeof(TheFutureOfPotions), nameof(TheFutureOfPotions.PotionToCardType))]
    private class HotWaxPatch
    {
        /*[HarmonyPostfix]
        private static void HotWaxTrashify(CardModel __instance, ref bool __result)
        {
            if (P03sIdea.P03Field.Get(__instance))
            {
                __result = true;
            }
        }*/
    }
}
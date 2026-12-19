using AncientsAwakened.AncientsAwakenedCode.Relics.Leshy;
using AncientsAwakened.AncientsAwakenedCode.Relics.LunaticCultist;
using AncientsAwakened.AncientsAwakenedCode.Relics.Mithrix;
using AncientsAwakened.AncientsAwakenedCode.Relics.Sebastian;
using BaseLib.Extensions;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace AncientsAwakened.AncientsAwakenedCode.Patches;

public static class RelicModelPatch
{
    // this patch exists because I'm too lazy to manually add an IsAllowedInternal argument to each of these relics.
    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.IsAllowed))]
    public class IsAllowedBlitz
    { 
        [HarmonyPostfix]
        public static void IsAllowed(RelicModel __instance, IRunState runState, ref bool __result)
        {
            if (runState.GameMode == GameMode.Blitz && notAllowedInBlitz.Contains(__instance.Id))
                __result = false;
            
        }
    }
    
    private static readonly HashSet<ModelId> notAllowedInBlitz = [
        ModelDb.GetId<PackRat>(),
        ModelDb.GetId<ProspectingPick>(),
        ModelDb.GetId<FallenStar>(),
        ModelDb.GetId<RefinedChlorophyte>(),
        ModelDb.GetId<EulogyZero>(),
        ModelDb.GetId<MonsoonCharm>(),
        ModelDb.GetId<SharedDesign>(),
        ModelDb.GetId<GlowingVial>(),
        ModelDb.GetId<MedicalKit>(),
        ModelDb.GetId<SebastiansScanner>(),
        ModelDb.GetId<ShippingRequest>(),
    ];
}
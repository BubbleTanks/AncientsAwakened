using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;

namespace AncientsAwakened.AncientsAwakenedCode.Patches;

public static class BundleScreen
{
    private const float NewSpacing = 350f;
    
    [HarmonyPatch(typeof(NChooseABundleSelectionScreen))]
    public class ReduceSpacingGaster
    { 
        [HarmonyTranspiler]
        [HarmonyPatch(nameof(NChooseABundleSelectionScreen._Ready))]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            var codeMatcher = new CodeMatcher(instructions, generator);

            var spacingMethod = AccessTools.Method(typeof(ReduceSpacingGaster), nameof(TweakSpacing));
            var bundles = AccessTools.Field(typeof(NChooseABundleSelectionScreen),
                nameof(NChooseABundleSelectionScreen._bundles));

            codeMatcher.MatchStartForward(
                    new CodeMatch(OpCodes.Conv_R4),
                    new CodeMatch(OpCodes.Call),
                    new CodeMatch(OpCodes.Ldc_R4)
                ).ThrowIfInvalid("Could not find call to first const")
                .Advance(3)
                .Insert(
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldfld, bundles),
                    new CodeInstruction(OpCodes.Call, spacingMethod)
                );
            
            codeMatcher.MatchStartForward(
                    new CodeMatch(OpCodes.Ldloc_0),
                    new CodeMatch(OpCodes.Call),
                    new CodeMatch(OpCodes.Ldc_R4)
                ).ThrowIfInvalid("Could not find call to second const")
                .Advance(3)
                .Insert(
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldfld, bundles),
                    new CodeInstruction(OpCodes.Call, spacingMethod)
                    );

            return codeMatcher.Instructions();
        }

        private static float TweakSpacing(float oldNumber, IReadOnlyList<IReadOnlyList<CardModel>> bundles)
        {
            return bundles.Count > 4 ? NewSpacing : oldNumber;
        }
    }
}
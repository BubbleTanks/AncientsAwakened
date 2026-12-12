using System.Reflection.Emit;
using AncientsAwakened.AncientsAwakenedCode.Cards.Leshy;
using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;

namespace AncientsAwakened.AncientsAwakenedCode.Patches;

public class CardGlowPatches
{
    // thank you to halfocused for these patches which I shamelessly stole.
    [HarmonyPatch(typeof(CardModel), "ShouldGlowGold", MethodType.Getter)]
    private class CardGlowPatch
    {
        [HarmonyPostfix]
        private static void MakeGlowGold(CardModel __instance, ref bool __result)
        {
            if (P03sIdea.P03Field.Get(__instance))
            {
                __result = true;
            }
        }
    }
    
    [HarmonyPatch(typeof(NHandCardHolder), nameof(NHandCardHolder.UpdateCard))]
    private class CardGlowTweakPatch
    {
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            var codeMatcher = new CodeMatcher(instructions, generator);

            var glowMethod = AccessTools.Method(typeof(CardGlowTweakPatch), nameof(TweakColor));
            
            codeMatcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldarg_0), //this
                new CodeMatch(OpCodes.Call), //get_CardNode
                new CodeMatch(OpCodes.Callvirt), //get_Model
                new CodeMatch(OpCodes.Callvirt), //CanPlay()
                new CodeMatch(OpCodes.Brtrue_S)

            ).ThrowIfInvalid("Could not find card model check");

            var getCardNodeMethod = codeMatcher.InstructionAt(1).operand;
            var getModelMethod = codeMatcher.InstructionAt(2).operand;

            codeMatcher.Advance(5);

            codeMatcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Call),
                new CodeMatch(OpCodes.Callvirt),
                new CodeMatch(OpCodes.Callvirt),

                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Call),
                new CodeMatch(OpCodes.Callvirt),
                new CodeMatch(OpCodes.Ldsfld), //
                /*
                 * We want to sneak in our method here
                 */
                new CodeMatch(OpCodes.Callvirt) //set_Modulate
            ).ThrowIfInvalid("Could not find glow color assignment");

            codeMatcher.Advance(8);

            codeMatcher.InsertAndAdvance(
                new CodeInstruction(OpCodes.Ldarg_0), //this
                new CodeInstruction(OpCodes.Call, getCardNodeMethod),
                new CodeInstruction(OpCodes.Callvirt, getModelMethod),
                new CodeInstruction(OpCodes.Call, glowMethod)
            );

            return codeMatcher.Instructions();
        }

        private static Color TweakColor(Color oldColor, CardModel cardModel)
        {
            return MarkedColor;
            return P03sIdea.P03Field.Get(cardModel) ? MarkedColor : oldColor;
        }
        
        private static readonly Color MarkedColor = new(70f/255f, 130f/255f, 180f/255f, 0.98f);
    }
}
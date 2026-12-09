using HarmonyLib;
using RimWorld;
using RimWorld.BaseGen;
using Verse;

namespace RemoteTech.Patches;

/// <summary>
///     Prevents Sparkweed farms from generating in faction bases. Plants potatoes instead.
/// </summary>
[HarmonyPatch(typeof(SymbolResolver_CultivatedPlants), nameof(SymbolResolver_CultivatedPlants.DeterminePlantDef),
    typeof(CellRect))]
internal static class CultivatedPlants_DeterminePlantDef
{
    public static void Postfix(ref ThingDef __result)
    {
        if (__result == ResourcesClass.Thing.rxPlantSparkweed)
        {
            __result = ThingDefOf.Plant_Potato;
        }
    }
}
using System.Collections.Generic;
using HarmonyLib;
using LCAnomalyOrdeals.Comps;
using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Defs;
using LCAnomalyOrdeals.Examinations;
using LCAnomalyOrdeals.Presentation;
using LCAnomalyOrdeals.Render;
using LCAnomalyOrdeals.Utilities;
using LCAnomalyOrdeals.Vfx;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAnomalyOrdeals.Patches
{
    [HarmonyPatch(typeof(GenHostility), nameof(GenHostility.HostileTo), new[] { typeof(Thing), typeof(Thing) })]
    internal static class OrdealHostilityPatch
    {
        private static bool Prefix(Thing a, Thing b, ref bool __result)
        {
            Pawn first = a as Pawn;
            Pawn second = b as Pawn;
            if (first == null || second == null)
            {
                return true;
            }

            bool firstIsOrdeal = OrdealTargetUtility.IsOrdealPawn(first);
            bool secondIsOrdeal = OrdealTargetUtility.IsOrdealPawn(second);
            if (!firstIsOrdeal && !secondIsOrdeal)
            {
                return true;
            }

            __result = firstIsOrdeal != secondIsOrdeal;
            return false;
        }
    }
}

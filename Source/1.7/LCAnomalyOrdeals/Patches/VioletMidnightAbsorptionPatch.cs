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
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.PreApplyDamage))]
    internal static class VioletMidnightAbsorptionPatch
    {
        private static bool Prefix(Pawn __instance, ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = MidnightOrdealWorker.TryAbsorbVioletDamage(__instance, dinfo) || WhiteOrdealWorker.TryAbsorbDamage(__instance, dinfo);
            return !absorbed;
        }
    }
}

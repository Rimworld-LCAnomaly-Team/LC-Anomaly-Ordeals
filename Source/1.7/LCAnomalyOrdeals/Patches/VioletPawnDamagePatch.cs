using HarmonyLib;
using LCAnomalyCore.Patch;
using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Examinations;
using Verse;

namespace LCAnomalyOrdeals.Patches
{
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.PostApplyDamage))]
    internal static class VioletPawnDamagePatch
    {
        private static void Postfix(Pawn __instance, DamageInfo dinfo, float totalDamageDealt)
        {
            if (totalDamageDealt > 0f
                && __instance.kindDef == OrdealDefOf.LCOrdeal_VioletDawn
                && dinfo.Instigator is Pawn attacker)
            {
                DawnOrdealWorker.NotifyVioletDamaged(__instance, attacker);
            }

            if (totalDamageDealt > 0f && dinfo.Instigator is Pawn instigator)
            {
                Patch_Verb_MeleeAttack_TryCastShot.NotifyMeleeHit(instigator, __instance);
                NoonOrdealWorker.NotifyIndigoDamage(instigator, totalDamageDealt);
            }

            if (totalDamageDealt > 0f && __instance.kindDef == OrdealDefOf.LCOrdeal_AmberDusk)
            {
                DuskOrdealWorker.NotifyAmberDamaged(__instance, totalDamageDealt);
            }

            if (totalDamageDealt > 0f && __instance.kindDef == OrdealDefOf.LCOrdeal_GreenMidnight)
            {
                MidnightOrdealWorker.NotifyGreenTowerDamaged(__instance, totalDamageDealt);
            }

            if (totalDamageDealt > 0f)
            {
                MidnightOrdealWorker.NotifyVioletShrineDamaged(__instance, totalDamageDealt);
                WhiteOrdealWorker.NotifyDamaged(__instance, totalDamageDealt);
            }
        }
    }
}

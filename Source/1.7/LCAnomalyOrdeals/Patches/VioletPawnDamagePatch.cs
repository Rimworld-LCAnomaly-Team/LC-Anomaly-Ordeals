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
                CompDawnOrdeal dawnComp = instigator.TryGetComp<CompDawnOrdeal>();
                if (dawnComp != null)
                {
                    dawnComp.NotifyMeleeAttack(__instance);
                }
                else
                {
                    CompCrimsonOrdeal crimsonComp = instigator.TryGetComp<CompCrimsonOrdeal>();
                    if (crimsonComp != null)
                    {
                        crimsonComp.NotifyMeleeAttack(__instance);
                    }
                    else
                    {
                        CompAmberOrdeal amberComp = instigator.TryGetComp<CompAmberOrdeal>();
                        if (amberComp != null)
                        {
                            amberComp.NotifyMeleeAttack(__instance);
                        }
                        else
                        {
                            CompGreenOrdeal greenComp = instigator.TryGetComp<CompGreenOrdeal>();
                            if (greenComp != null)
                            {
                                greenComp.NotifyMeleeAttack(__instance);
                            }
                            else
                            {
                                CompWhiteAndIndigoOrdeal wiComp = instigator.TryGetComp<CompWhiteAndIndigoOrdeal>();
                                if (wiComp != null)
                                {
                                    wiComp.NotifyMeleeAttack(__instance);
                                }
                                else if (OrdealTargetUtility.IsOrdealPawn(instigator))
                                {
                                    CompOrdealAnimator.TriggerAttackOn(instigator, 26);
                                }
                            }
                        }
                    }
                }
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

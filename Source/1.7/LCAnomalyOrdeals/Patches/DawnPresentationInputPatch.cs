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
    [HarmonyPatch(typeof(UIRoot), nameof(UIRoot.UIRootOnGUI))]
    internal static class DawnPresentationInputPatch
    {
        private static void Prefix()
        {
            GameComponent_DawnPresentation.FilterCurrentInput();
            GameComponent_NoonPresentation.FilterCurrentInput();
            GameComponent_DuskPresentation.FilterCurrentInput();
            GameComponent_MidnightPresentation.FilterCurrentInput();
            GameComponent_WhitePresentation.FilterCurrentInput();
        }
    }
}

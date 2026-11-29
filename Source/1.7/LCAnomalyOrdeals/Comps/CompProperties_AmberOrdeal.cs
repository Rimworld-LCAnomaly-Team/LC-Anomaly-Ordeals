using System;
using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Render;
using LCAnomalyOrdeals.Utilities;
using LCAnomalyOrdeals.Vfx;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;
using LCDamageDefOf = LCAnomalyCore.Defs.DamageDefOf;

namespace LCAnomalyOrdeals.Comps
{
    /// <summary>琥珀黄昏与琥珀午夜多部件骨骼动画与钻地/裂颚孵化机制配置。</summary>
    public class CompProperties_AmberOrdeal : CompProperties
    {
        public AmberOrdealTier tier = AmberOrdealTier.Dusk;
        public float emergenceRadius = 3.8f;
        public float emergenceDamageMin = 24f;
        public float emergenceDamageMax = 34f;
        public float spawnShockwaveRadius = 4.6f;

        public CompProperties_AmberOrdeal()
        {
            compClass = typeof(CompAmberOrdeal);
        }
    }
}

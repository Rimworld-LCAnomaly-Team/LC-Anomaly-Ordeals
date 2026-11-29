using System;
using System.Collections.Generic;
using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Render;
using LCAnomalyOrdeals.Utilities;
using LCAnomalyOrdeals.Vfx;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;
using LCDamageDefOf = LCAnomalyCore.Defs.DamageDefOf;

namespace LCAnomalyOrdeals.Comps
{
    /// <summary>深红正午与深红黄昏核心行为与多部件骨骼动画状态机配置。</summary>
    public class CompProperties_CrimsonOrdeal : CompProperties
    {
        public CrimsonOrdealTier tier = CrimsonOrdealTier.Noon;
        public float noonSpecialDamageMin = 15f;
        public float noonSpecialDamageMax = 20f;
        public float duskRollDamageMin = 15f;
        public float duskRollDamageMax = 20f;
        public float duskRollHitRadius = 2.75f;
        public int duskRollDurationTicks = 56;
        public int duskAutonomousRollCooldownTicks = 660;

        public CompProperties_CrimsonOrdeal()
        {
            compClass = typeof(CompCrimsonOrdeal);
        }
    }
}

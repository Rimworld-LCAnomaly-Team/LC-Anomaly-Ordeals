using System;
using System.Collections.Generic;
using System.Linq;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Interface;
using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Defs;
using LCAnomalyOrdeals.Examinations;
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
    /// <summary>黎明考验单位核心组件配置（绑定 4 套原生骨骼动画与原版机制参数）。</summary>
    public class CompProperties_DawnOrdeal : CompProperties
    {
        public DawnOrdealArchetype archetype = DawnOrdealArchetype.Amber;
        public int crimsonTamperDurationTicks = 540;
        public int greenExecutionDurationTicks = 210;
        public int violetSporeIntervalTicks = 180;
        public float violetSporeRadius = 4.6f;
        public float violetSporeDamage = 4.5f;

        public CompProperties_DawnOrdeal()
        {
            compClass = typeof(CompDawnOrdeal);
        }
    }
}

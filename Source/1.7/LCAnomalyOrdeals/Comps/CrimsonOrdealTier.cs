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
    /// <summary>深红考验高阶实体层级（正午《汁水大合唱》 / 黄昏《绝顶之战》）。</summary>
    public enum CrimsonOrdealTier
    {
        Noon = 0,
        Dusk = 1
    }
}

using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Render;
using LCAnomalyOrdeals.Vfx;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAnomalyOrdeals.Comps
{
    /// <summary>翠绿正午、黄昏工厂与午夜终末螺旋骨骼动画状态机配置。</summary>
    public class CompProperties_GreenOrdeal : CompProperties
    {
        public GreenOrdealTier tier = GreenOrdealTier.Noon;

        public CompProperties_GreenOrdeal()
        {
            compClass = typeof(CompGreenOrdeal);
        }
    }
}

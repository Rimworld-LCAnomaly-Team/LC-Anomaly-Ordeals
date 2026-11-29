using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Render;
using LCAnomalyOrdeals.Vfx;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAnomalyOrdeals.Comps
{
    /// <summary>清道夫、四色收尾人与爪牙多部件骨骼动画状态机配置。</summary>
    public class CompProperties_WhiteAndIndigoOrdeal : CompProperties
    {
        public WhiteOrIndigoArchetype archetype = WhiteOrIndigoArchetype.IndigoSweeper;

        public CompProperties_WhiteAndIndigoOrdeal()
        {
            compClass = typeof(CompWhiteAndIndigoOrdeal);
        }
    }
}

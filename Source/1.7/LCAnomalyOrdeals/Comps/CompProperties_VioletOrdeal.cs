using LCAnomalyOrdeals.DefOfs;
using LCAnomalyOrdeals.Render;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAnomalyOrdeals.Comps
{
    /// <summary>紫罗兰正午与紫罗兰午夜四色祭坛骨骼动画状态机配置。</summary>
    public class CompProperties_VioletOrdeal : CompProperties
    {
        public VioletOrdealArchetype archetype = VioletOrdealArchetype.NoonMonolith;

        public CompProperties_VioletOrdeal()
        {
            compClass = typeof(CompVioletOrdeal);
        }
    }
}

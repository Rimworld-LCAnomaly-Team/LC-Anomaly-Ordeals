using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace LCAnomalyOrdeals.Render
{
    /// <summary>考验实体动画组件配置。</summary>
    public class CompProperties_OrdealAnimator : CompProperties
    {
        public CompProperties_OrdealAnimator()
        {
            compClass = typeof(CompOrdealAnimator);
        }
    }
}

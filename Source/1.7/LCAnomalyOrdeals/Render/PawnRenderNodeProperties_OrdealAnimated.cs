using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace LCAnomalyOrdeals.Render
{
    /// <summary>考验多帧动态渲染节点配置。</summary>
    public class PawnRenderNodeProperties_OrdealAnimated : PawnRenderNodeProperties
    {
        public PawnRenderNodeProperties_OrdealAnimated()
        {
            nodeClass = typeof(PawnRenderNode_OrdealAnimated);
            workerClass = typeof(PawnRenderNodeWorker_OrdealAnimated);
            pawnType = RenderNodePawnType.Any;
        }
    }
}

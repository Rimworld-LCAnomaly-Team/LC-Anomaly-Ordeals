using System.Collections.Generic;
using LCAnomalyOrdeals.Comps;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAnomalyOrdeals.Render
{
    /// <summary>
    /// 考验多部件 Spine 骨骼渲染节点属性定义（对齐异想体 PawnRenderTreeDef 标准）。
    /// 支持左右水平镜像贴图、警戒/狂暴切换贴图、透明发光核心、钻地隐藏、条件显示（如翠绿午夜激光核心）与独立旋转角度（360°激光塔）。
    /// </summary>
    public class PawnRenderNodeProperties_DawnPart : PawnRenderNodeProperties
    {
        public bool isGroupRoot = false;
        public float drawScale = 1.65f;
        public string texPathLeft;
        public string altTexPath;
        public string altTexPathLeft;
        public bool useAltWhenAlert = false;
        public bool useTransparentShader = false;
        public bool isChargeCore = false;
        public bool showOnlyWhenAlert = false;
        public bool useEmitterSpin = false;

        public PawnRenderNodeProperties_DawnPart()
        {
            nodeClass = typeof(PawnRenderNode_DawnPart);
            workerClass = typeof(PawnRenderNodeWorker_DawnPart);
            pawnType = RenderNodePawnType.Any;
        }

        public override void ResolveReferences()
        {
            base.ResolveReferences();
            if (isGroupRoot)
            {
                useGraphic = false;
            }
        }
    }
}

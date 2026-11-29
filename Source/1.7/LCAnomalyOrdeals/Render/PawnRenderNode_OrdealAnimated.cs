using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace LCAnomalyOrdeals.Render
{
    /// <summary>
    /// 考验实体动态渲染节点：按动作状态（Idle / Move / Attack / Special）在主线程安全缓存并切换多帧 Spine 渲染贴图。
    /// </summary>
    public class PawnRenderNode_OrdealAnimated : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> graphicCache = new Dictionary<string, Graphic>();

        public PawnRenderNode_OrdealAnimated(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnKindLifeStage stage = pawn?.ageTracker?.CurKindLifeStage;
            return stage?.bodyGraphicData?.Graphic;
        }

        public Graphic GetOrLoadFrameGraphic(Pawn pawn, string suffix)
        {
            PawnKindLifeStage stage = pawn?.ageTracker?.CurKindLifeStage;
            GraphicData data = stage?.bodyGraphicData;
            if (data == null || data.texPath.NullOrEmpty())
            {
                return null;
            }

            string fullPath = string.IsNullOrEmpty(suffix) ? data.texPath : data.texPath + suffix;
            if (graphicCache.TryGetValue(fullPath, out Graphic cached))
            {
                return cached;
            }

            if (!UnityData.IsInMainThread)
            {
                return data.Graphic;
            }

            // 检查 _south 或 _east 是否存在，避免 ContentFinder 报错刷屏
            if (!string.IsNullOrEmpty(suffix)
                && ContentFinder<Texture2D>.Get(fullPath + "_east", reportFailure: false) == null
                && ContentFinder<Texture2D>.Get(fullPath + "_south", reportFailure: false) == null)
            {
                graphicCache[fullPath] = null;
                return null;
            }

            Graphic created = GraphicDatabase.Get<Graphic_Multi>(
                fullPath,
                ShaderDatabase.Cutout,
                data.drawSize,
                data.color,
                data.colorTwo);
            graphicCache[fullPath] = created;
            return created;
        }
    }
}

using System.Collections.Generic;
using LCAnomalyOrdeals.Comps;
using LCAnomalyCore.Render;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAnomalyOrdeals.Render
{
    /// <summary>考验多部件 Spine 骨骼渲染节点。</summary>
    public class PawnRenderNode_DawnPart : PawnRenderNode
    {
        private readonly Dictionary<string, Graphic> cachedGraphics = new Dictionary<string, Graphic>();
        internal readonly IOrdealArticulatedComp Motion;
        private (bool left, bool alert, bool hidden)? drawnState;

        public PawnRenderNodeProperties_DawnPart PartProps => Props as PawnRenderNodeProperties_DawnPart;

        public PawnRenderNode_DawnPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
            Motion = FindArticulatedComp(pawn);
        }

        // The engine caches draw requests, including sprite UVs. Only the group root needs
        // to compare state. Hidden parts never reach GetMesh, including the whole tree underground.
        private (bool left, bool alert, bool hidden) VisualState =>
            (Motion.IsFacingLeft, Motion.IsAlertVisual, Motion.IsBurrowedHidden);

        public override bool RecacheRequested => base.RecacheRequested ||
            (drawnState.HasValue && drawnState.Value != VisualState);

        internal void RecordGroupState()
        {
            if (PartProps?.isGroupRoot == true && Motion != null) drawnState = VisualState;
        }

        public override bool FlipGraphic(PawnDrawParms parms) => false;

        public static IOrdealArticulatedComp FindArticulatedComp(Pawn pawn)
        {
            if (pawn?.AllComps == null)
            {
                return null;
            }

            List<ThingComp> comps = pawn.AllComps;
            for (int i = 0; i < comps.Count; i++)
            {
                if (comps[i] is IOrdealArticulatedComp articulated)
                {
                    return articulated;
                }
            }

            return null;
        }

        public bool ShouldUseLeftFacing(PawnDrawParms parms)
        {
            if (parms.Portrait)
            {
                return false;
            }

            IOrdealArticulatedComp comp = Motion;
            if (comp != null)
            {
                return comp.IsFacingLeft;
            }

            return parms.facing == Rot4.West;
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            if (meshSet == null) return null;
            // A raw 1x1 quad samples every sprite on the atlas if the directional graphic is not ready.
            return ResolveGraphic(parms)?.MeshAt(Rot4.South);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            if (PartProps != null && (PartProps.isGroupRoot || !PartProps.useGraphic))
            {
                return null;
            }

            return MeshPool.GetMeshSetForSize(1f, 1f);
        }

        public Graphic GetCachedGraphic(string path)
        {
            if (path.NullOrEmpty())
            {
                return null;
            }

            if (cachedGraphics.TryGetValue(path, out Graphic existing) && existing != null)
            {
                return existing;
            }

            if (!UnityData.IsInMainThread)
            {
                return null;
            }

            Shader shader = (PartProps != null && PartProps.useTransparentShader)
                ? ShaderDatabase.Transparent
                : ShaderDatabase.Cutout;

            Graphic created = GraphicDatabase.Get<Graphic_LCAtlasSprite>(path, shader, Vector2.one, Color.white);
            if (created != null)
            {
                cachedGraphics[path] = created;
            }

            return created;
        }

        public Graphic ResolveGraphic(PawnDrawParms parms)
        {
            PawnRenderNodeProperties_DawnPart p = PartProps;
            if (p == null || p.isGroupRoot || !p.useGraphic)
            {
                return null;
            }

            bool left = ShouldUseLeftFacing(parms);
            bool useAlt = false;
            if (!parms.Portrait && p.useAltWhenAlert)
            {
                IOrdealArticulatedComp comp = Motion;
                if (comp != null && comp.IsAlertVisual)
                {
                    useAlt = true;
                }
            }

            string path;
            if (useAlt && (!p.altTexPath.NullOrEmpty() || !p.altTexPathLeft.NullOrEmpty()))
            {
                path = left && !p.altTexPathLeft.NullOrEmpty() ? p.altTexPathLeft : p.altTexPath;
            }
            else
            {
                path = left && !p.texPathLeft.NullOrEmpty() ? p.texPathLeft : p.texPath;
            }

            return GetCachedGraphic(path);
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            PawnRenderNodeProperties_DawnPart p = PartProps;
            if (p == null || p.isGroupRoot || !p.useGraphic || p.texPath.NullOrEmpty())
            {
                return null;
            }

            return GetCachedGraphic(p.texPath);
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            PawnRenderNodeProperties_DawnPart p = PartProps;
            if (p == null || p.isGroupRoot || !p.useGraphic)
            {
                yield break;
            }

            foreach (string candidate in new[] { p.texPath, p.texPathLeft, p.altTexPath, p.altTexPathLeft })
            {
                Graphic g = GetCachedGraphic(candidate);
                if (g != null)
                {
                    yield return g;
                }
            }
        }
    }
}

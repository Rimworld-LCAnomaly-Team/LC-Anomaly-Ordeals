using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace LCAnomalyOrdeals.Vfx
{
    internal sealed class OrdealVfxInstance
    {
        public OrdealVfxKind Kind;
        public string TexPath;
        public string CoreTexPath;
        public Vector3 Origin;
        public float AngleDegrees;
        public float Length;
        public float Width;
        public float StartRadius;
        public float EndRadius;
        public float ArcDegrees;
        public float RotateSpeed;
        public float RiseHeight;
        public Color Color;
        public int StartTick;
        public int DurationTicks;
        public bool Additive;
        public Pawn AttachedPawn;
        // 同一特效的纹理和 RGB 固定，淡入淡出只更换透明度档位。
        internal Material[] Variants, CoreVariants;

        private Rect footprint;

        // 幅度取整段动画的最大值。激光覆盖两端和最大脉冲宽度，旋转四边形用半对角线。
        public void PrepareBounds()
        {
            float x = Origin.x, z = Origin.z;
            float extent = Mathf.Max(Mathf.Abs(StartRadius), Mathf.Abs(EndRadius));
            switch (Kind)
            {
                case OrdealVfxKind.Beam:
                    float angle = AngleDegrees * Mathf.Deg2Rad;
                    float dx = Mathf.Cos(angle) * Length, dz = Mathf.Sin(angle) * Length;
                    float pad = Mathf.Abs(Width) * .56f;
                    footprint = Rect.MinMaxRect(x + Mathf.Min(0f, dx) - pad, z + Mathf.Min(0f, dz) - pad,
                        x + Mathf.Max(0f, dx) + pad, z + Mathf.Max(0f, dz) + pad);
                    return;
                case OrdealVfxKind.FanSweep:
                    extent = Mathf.Abs(Length) + Mathf.Abs(Width) * .5f;
                    break;
                case OrdealVfxKind.StrikeSprite:
                    extent = .71f * extent + Mathf.Abs(RiseHeight);
                    break;
                case OrdealVfxKind.PawnAura:
                    x = 0f;
                    z = RiseHeight;
                    extent *= 1.48f;
                    break;
                default:
                    extent *= 1.45f;
                    break;
            }
            footprint = new Rect(x - extent, z - extent, 2f * extent, 2f * extent);
        }

        public bool Overlaps(Rect view)
        {
            Rect bounds = footprint;
            if (Kind == OrdealVfxKind.PawnAura)
            {
                var position = AttachedPawn.DrawPos;
                bounds.x += position.x;
                bounds.y += position.z;
            }
            return view.Overlaps(bounds);
        }
    }
}

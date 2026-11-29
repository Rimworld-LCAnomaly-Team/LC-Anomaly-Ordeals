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
    }
}

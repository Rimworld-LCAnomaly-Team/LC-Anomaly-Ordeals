using System;
using System.Collections.Generic;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.GameComponent;
using LCAnomalyCore.Settings;
using LCAnomalyOrdeals.Utilities;
using LCAnomalyStory;
using LCAnomalyStory.Components;
using LCAnomalyStory.Defs;
using RimWorld;
using Verse;

namespace LCAnomalyOrdeals.Meltdown
{
    /// <summary>
    /// 考验实体警报联动组件：当场存在在场高阶考验实体时，抬升全设施最低警报点数并触发对应阶梯警报（一/二/三阶警报音乐与横幅）。
    /// </summary>
    public class GameComponent_OrdealWarningBridge : Verse.GameComponent
    {
        public GameComponent_OrdealWarningBridge(Game game)
        {
        }

        /// <inheritdoc />
        public override void GameComponentTick()
        {
            if (Find.TickManager == null
                || Find.TickManager.TicksGame % 90 != 0
                || Setting_LCAnomalyCore_Main.Settings?.If_EnableLCWarning != true
                || GameComponent_LC.Instance == null
                || Find.Maps == null)
            {
                return;
            }

            int peakPoints = 0;
            for (int m = 0; m < Find.Maps.Count; m++)
            {
                IReadOnlyList<Pawn> pawns = Find.Maps[m]?.mapPawns?.AllPawnsSpawned;
                if (pawns == null)
                {
                    continue;
                }

                for (int p = 0; p < pawns.Count; p++)
                {
                    Pawn pawn = pawns[p];
                    if (pawn == null || pawn.Dead || pawn.Destroyed || !OrdealTargetUtility.IsOrdealPawn(pawn))
                    {
                        continue;
                    }

                    int pts = GetWarningPointsForOrdealKind(pawn.kindDef?.defName);
                    if (pts > peakPoints)
                    {
                        peakPoints = pts;
                    }
                }
            }

            if (peakPoints > 0 && GameComponent_LC.Instance.CurWarningPoints < peakPoints)
            {
                GameComponent_LC.Instance.CurWarningPoints = peakPoints;
            }
        }

        /// <summary>根据考验实体 PawnKind defName 返回对应警报点数下限。</summary>
        public static int GetWarningPointsForOrdealKind(string kindDefName)
        {
            if (string.IsNullOrEmpty(kindDefName))
            {
                return 0;
            }

            if (kindDefName.StartsWith("LCOrdeal_White", StringComparison.Ordinal)
                || kindDefName.IndexOf("Midnight", StringComparison.Ordinal) >= 0)
            {
                return 85;
            }

            if (kindDefName.IndexOf("Dusk", StringComparison.Ordinal) >= 0)
            {
                return 55;
            }

            if (kindDefName.IndexOf("Noon", StringComparison.Ordinal) >= 0)
            {
                return 35;
            }

            if (kindDefName.IndexOf("Dawn", StringComparison.Ordinal) >= 0)
            {
                return 15;
            }

            return 0;
        }
    }
}

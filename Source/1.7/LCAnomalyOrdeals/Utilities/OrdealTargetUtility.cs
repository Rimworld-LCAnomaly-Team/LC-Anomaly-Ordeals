using System;
using System.Collections.Generic;
using System.Linq;
using LCAnomalyCore.GameComponent;
using LCAnomalyStory;
using LCAnomalyStory.Components;
using RimWorld;
using Verse;

namespace LCAnomalyOrdeals.Utilities
{
    internal static class OrdealTargetUtility
    {
        internal static bool IsOrdealPawn(Pawn pawn)
        {
            return pawn?.kindDef?.defName?.StartsWith("LCOrdeal_", StringComparison.Ordinal) == true;
        }

        internal static bool IsValidTarget(Pawn pawn)
        {
            return pawn != null
                && pawn.Spawned
                && !pawn.Dead
                && !pawn.Destroyed
                && !IsOrdealPawn(pawn);
        }

        internal static List<Pawn> AllTargets(Map map)
        {
            // 伤害可能改变在图列表。先固定本次目标的顺序，避免边结算边遍历原列表。
            if (map == null) return new();
            var pawns = map.mapPawns.AllPawnsSpawned;
            var result = new List<Pawn>(pawns.Count);
            for (int i = 0; i < pawns.Count; i++)
                if (IsValidTarget(pawns[i])) result.Add(pawns[i]);
            return result;
        }

        internal static int TargetCount(Map map)
        {
            if (map == null) return 0;
            var pawns = map.mapPawns.AllPawnsSpawned;
            int count = 0;
            for (int i = 0; i < pawns.Count; i++)
                if (IsValidTarget(pawns[i])) count++;
            return count;
        }

        internal static List<Building> SabotageTargets(Map map)
        {
            var result = new List<Building>();
            foreach (Building building in map.listerBuildings.allBuildingsColonist)
                if (building.Faction == Faction.OfPlayer &&
                    (building.def.defName == "LC_ContainmentTerminal" || building.TryGetComp<CompPowerTrader>() != null))
                    result.Add(building);
            return result;
        }

        /// <summary>
        /// 考验镇压成功奖励闭环：记录考验镇压次数、向已开放部门发放分层经验、并补满主管战术子弹。
        /// </summary>
        internal static void GrantOrdealSuppressionLoopRewards(Map map, int tier)
        {
            GameComponent_CompanyDevelopment dev = StoryComponents.Development;
            if (dev != null)
            {
                dev.RecordStatistic("ordealsSuppressed", 1L);
                long expGain = Math.Max(1, tier) * 2L;
                foreach (string deptDefName in dev.OpenDepartments.ToList())
                {
                    dev.RecordStatistic("departmentExperience." + deptDefName, expGain);
                }
            }

            if (map != null)
            {
                GameComponent_LC.Instance?.RefillManagerBullets(map);
            }
        }
    }
}

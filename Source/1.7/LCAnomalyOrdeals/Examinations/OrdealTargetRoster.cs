using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using LCAnomalyStory.Examinations;
using Verse;

namespace LCAnomalyOrdeals.Examinations;

/// <summary>沿用考验存档中的地图编号和逗号分隔的单位编号。缓存只含整数，不引用地图或单位。</summary>
internal sealed class OrdealTargetRoster(string mapKey, string targetKey)
{
    // 存档字符串不可变。读档、增援、重试和外部改写都会提供新的键，旧键可随考验释放。
    private static readonly ConditionalWeakTable<string, ParsedIds> Cache = new();

    private sealed class ParsedIds
    {
        internal readonly List<int> Order = new();
        internal readonly HashSet<int> Members = new();
        internal readonly bool NeedsRewrite;

        internal ParsedIds(string text)
        {
            if (text.Length == 0) return;
            ReadOnlySpan<char> ids = text.AsSpan();
            foreach (Range part in ids.Split(','))
            {
                if (int.TryParse(ids[part], out int id) && Members.Add(id))
                    Order.Add(id);
                else
                    NeedsRewrite = true;
            }
        }
    }

    private ParsedIds Read(ExaminationContext context) =>
        Cache.GetValue(context.GetString(targetKey, string.Empty) ?? string.Empty, static text => new ParsedIds(text));

    internal Map FindMap(ExaminationContext context)
    {
        int id = (int)context.GetLong(mapKey, -1L);
        var maps = Find.Maps;
        for (int i = 0; i < maps.Count; ++i)
            if (maps[i].uniqueID == id) return maps[i];
        return null;
    }

    // 特殊行动可能造成死亡或产生增援，保留本次行动的独立快照和原有地图顺序。
    internal List<Pawn> Refresh(ExaminationContext context, Map map)
    {
        var ids = Read(context);
        var pawns = map.mapPawns.AllPawnsSpawned;
        var targets = new List<Pawn>(Math.Min(ids.Order.Count, pawns.Count));
        bool changed = ids.NeedsRewrite;
        for (int i = 0; i < pawns.Count && targets.Count < ids.Order.Count; ++i)
        {
            Pawn pawn = pawns[i];
            if (!ids.Members.Contains(pawn.thingIDNumber) || pawn.Dead || pawn.Destroyed) continue;
            if (ids.Order[targets.Count] != pawn.thingIDNumber) changed = true;
            targets.Add(pawn);
        }
        if (changed || targets.Count != ids.Order.Count)
            context.SetString(targetKey, string.Join(",", targets.Select(pawn => pawn.thingIDNumber)));
        return targets;
    }

    // Tick 与结算之间目标可能已经离图。只需判断胜负时找到第一个在场目标即可。
    internal int Count(ExaminationContext context, Map map, bool stopAtFirst = false)
    {
        var ids = Read(context).Members;
        var pawns = map.mapPawns.AllPawnsSpawned;
        int count = 0;
        for (int i = 0; i < pawns.Count && count < ids.Count; ++i)
        {
            Pawn pawn = pawns[i];
            if (!ids.Contains(pawn.thingIDNumber) || pawn.Dead || pawn.Destroyed) continue;
            if (stopAtFirst) return 1;
            ++count;
        }
        return count;
    }

    internal void Append(ExaminationContext context, IEnumerable<int> ids) =>
        context.SetString(targetKey, string.Join(",", Read(context).Order.Concat(ids).Distinct()));

    internal void Cleanup(ExaminationContext context)
    {
        var ids = Read(context).Members;
        if (ids.Count == 0) return;
        foreach (Map map in Find.Maps)
        {
            // Destroy 会修改地图单位集合，不能边遍历边销毁。
            var targets = map.mapPawns.AllPawnsSpawned.Where(p => ids.Contains(p.thingIDNumber)).ToList();
            foreach (Pawn pawn in targets)
                if (!pawn.Destroyed) pawn.Destroy(DestroyMode.Vanish);
        }
    }
}

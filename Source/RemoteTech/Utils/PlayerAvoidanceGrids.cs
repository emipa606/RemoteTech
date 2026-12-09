using System;
using System.Collections.Generic;
using System.Reflection;
using RemoteTech.Patches;
using RimWorld;
using Unity.Collections;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RemoteTech;

/// <summary>
///     Allows to maintain per-map avoidance grids for use by player pawns.
///     This enables things to create no-go zones that only colonists and their allies know about.
///     Buildings can already do this in vanilla, but this enables non-buildings to achieve the avoidance effect.
///     Used patches: <see cref="PawnUtility_TryGetAvoidGrid" />, <see cref="PawnUtility_KnownDangerAt" />
/// </summary>
public static class PlayerAvoidanceGrids
{
    private static readonly List<PlayerAvoidanceGrid> grids = [];

    public static void AddAvoidanceSource(Thing source, int pathCost)
    {
        AssertMap(source);
        pathCost = Mathf.Max(0, pathCost);
        if (!TryGetGridForMap(source.Map.uniqueID, out var grid))
        {
            grid = new PlayerAvoidanceGrid(source.Map);
            grids.Add(grid);
        }

        var cellIndex = CellIndicesUtility.CellToIndex(source.Position, source.Map.Size.x);
        var previousCost = CalculatePathCostInCell(grid, cellIndex);
        var currentCost = Mathf.Min(byte.MaxValue, previousCost + pathCost);
        grid.byteGrid[cellIndex] = (byte)currentCost;
        grid.sources.Add(new AvoidanceSource(source.thingIDNumber, cellIndex, currentCost - previousCost));
    }

    public static void RemoveAvoidanceSource(Thing source)
    {
        AssertMap(source);
        if (!TryGetGridForMap(source.Map.uniqueID, out var grid))
        {
            return;
        }

        var thingId = source.thingIDNumber;
        var sources = grid.sources;
        for (var i = sources.Count - 1; i >= 0; i--)
        {
            if (sources[i].thingId == thingId)
            {
                sources.RemoveAt(i);
            }
        }

        if (sources.Count == 0)
        {
            DiscardMap(source.Map);
        }
        else
        {
            var cellIndex = CellIndicesUtility.CellToIndex(source.Position, source.Map.Size.x);
            grid.byteGrid[cellIndex] = (byte)CalculatePathCostInCell(grid, cellIndex);
        }
    }

    public static AvoidGrid TryGetAvoidGridForMap(Map map)
    {
        if (map == null || !TryGetGridForMap(map.uniqueID, out var grid))
        {
            return null;
        }

        var avoid = new AvoidGrid(map);

        try
        {
            var avoidType = typeof(AvoidGrid);
            var gridField = avoidType.GetField("grid", BindingFlags.NonPublic | BindingFlags.Instance);
            var gridDirtyField = avoidType.GetField("gridDirty", BindingFlags.NonPublic | BindingFlags.Instance);

            if (gridField == null || gridDirtyField == null)
            {
                return avoid;
            }

            var nativeArrayObj = gridField.GetValue(avoid);

            var numCells = map.cellIndices.NumGridCells;
            for (var i = 0; i < numCells; i++)
            {
                var cell = map.cellIndices.IndexToCell(i);
                var value = grid.byteGrid[i];

                var indexer = avoidType.GetProperty("Item");
                var setMethod = indexer?.GetSetMethod(true);
                if (setMethod != null)
                {
                    setMethod.Invoke(avoid, [cell, value]);
                }
                else
                {
                    var nativeArray = (NativeArray<byte>)(nativeArrayObj ?? new NativeArray<byte>());
                    nativeArray[i] = value;
                    gridField.SetValue(avoid, nativeArray);
                }
            }

            gridDirtyField.SetValue(avoid, false);
        }
        catch (Exception)
        {
            return avoid;
        }

        return avoid;
    }

    private static bool ShouldAvoidCell(Map map, IntVec3 cell)
    {
        if (map == null || !cell.InBounds(map) || !TryGetGridForMap(map.uniqueID, out var grid))
        {
            return false;
        }

        var cellIndex = CellIndicesUtility.CellToIndex(cell, map.Size.x);
        return grid.byteGrid[cellIndex] > 0;
    }

    public static bool PawnShouldAvoidCell(Pawn pawn, IntVec3 cell)
    {
        return PawnHasPlayerAvoidanceGridKnowledge(pawn) && ShouldAvoidCell(pawn.Map, cell);
    }

    public static void ClearAllMaps()
    {
        grids.Clear();
    }

    public static void DiscardMap(Map map)
    {
        if (map == null)
        {
            throw new ArgumentNullException(nameof(map));
        }

        for (var i = grids.Count - 1; i >= 0; i--)
        {
            if (grids[i].mapId == map.uniqueID)
            {
                grids.RemoveAt(i);
            }
        }
    }

    public static bool PawnHasPlayerAvoidanceGridKnowledge(Pawn p)
    {
        if (p == null)
        {
            return false;
        }

        var playerFaction = Faction.OfPlayer;
        return p.Faction != null && !p.Faction.HostileTo(playerFaction)
               || p.guest is { Released: true }
               || p.IsPrisoner && p.HostFaction == playerFaction
               || p.Faction == null && p.RaceProps.Humanlike;
    }

    private static bool TryGetGridForMap(int mapId, out PlayerAvoidanceGrid grid)
    {
        for (var i = 0; i < grids.Count; i++)
        {
            if (grids[i].mapId != mapId)
            {
                continue;
            }

            grid = grids[i];
            return true;
        }

        grid = new PlayerAvoidanceGrid();
        return false;
    }

    private static void AssertMap(Thing source)
    {
        if (source.Map == null)
        {
            throw new ArgumentException($"Source thing does not belong to a map: {source}");
        }
    }

    private static int CalculatePathCostInCell(PlayerAvoidanceGrid grid, int cellIndex)
    {
        var sources = grid.sources;
        var pathCostSum = 0;
        for (var i = 0; i < sources.Count; i++)
        {
            if (sources[i].cellIndex == cellIndex)
            {
                pathCostSum += sources[i].addedCost;
            }
        }

        return pathCostSum;
    }

    private struct PlayerAvoidanceGrid(Map map)
    {
        public readonly int mapId = map.uniqueID;
        public readonly ByteGrid byteGrid = new(map);
        public readonly List<AvoidanceSource> sources = [];
    }

    private struct AvoidanceSource(int thingId, int cellIndex, int addedCost)
    {
        public readonly int thingId = thingId;
        public readonly int cellIndex = cellIndex;
        public readonly int addedCost = addedCost;
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RemoteTech;

/// <summary>
///     A mining explosive that affects an area of a square with the corners cut off.
/// </summary>
public class Building_MiningExplosiveSquare : Building_MiningExplosive
{
    public static List<IntVec3> GetAffectedCellsSquareAtPosition(IntVec3 position, float radius)
    {
        var radiusInt = (int)Mathf.Clamp(Mathf.Round(radius), 0, 25);
        var finalCells = new List<IntVec3>();
        var corners = new List<IntVec3>
        {
            new(position.x - radiusInt, 0, position.z - radiusInt),
            new(position.x + radiusInt, 0, position.z - radiusInt),
            new(position.x - radiusInt, 0, position.z + radiusInt),
            new(position.x + radiusInt, 0, position.z + radiusInt)
        };
        var cellRect = new CellRect(position.x - radiusInt, position.z - radiusInt, (radiusInt * 2) + 1,
            (radiusInt * 2) + 1);
        if (radiusInt > 0)
        {
            foreach (var cell in cellRect.Where(c => !corners.Contains(c)))
            {
                finalCells.Add(cell);
            }
        }
        else
        {
            finalCells.Add(position);
        }

        return finalCells;
    }


    protected override List<IntVec3> GetAffectedCellsAtPosition(IntVec3 position, float radius)
    {
        return GetAffectedCellsSquareAtPosition(position, radius);
    }
}
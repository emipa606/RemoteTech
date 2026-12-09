using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RemoteTech;

/// <summary>
///     Issues jobs on behalf of Building_FoamWall to do smoothing work on it when it is appropriately designated
/// </summary>
public class WorkGiver_FoamWall : WorkGiver_Scanner
{
    public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
    {
        var designations =
            pawn.Map.designationManager.SpawnedDesignationsOfDef(ResourcesClass.Designation.rxFoamWallSmooth);
        foreach (var thing in designations.Select(d => d.target.Thing))
        {
            if (thing == null)
            {
                continue;
            }

            yield return thing;
        }
    }

    public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
    {
        if (t is not Building_FoamWall { Spawned: true } ||
            !pawn.CanReserveAndReach(t, PathEndMode.Touch, Danger.Deadly))
        {
            return null;
        }

        return JobMaker.MakeJob(ResourcesClass.Job.rxSmoothFoamWall, t);
    }
}
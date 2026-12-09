using Verse;
using Verse.Sound;

namespace RemoteTech;

/// <summary>
///     A remote explosive that creates things on detonation.
/// </summary>
public class CompChemicalExplosive : CompCustomExplosive
{
    private CompProperties_ChemicalExplosive customProps;

    public override void Initialize(CompProperties props)
    {
        base.Initialize(props);
        customProps = (CompProperties_ChemicalExplosive)props;
    }

    protected override void Detonate()
    {
        var stackCount = parent.stackCount;
        base.Detonate();
        if (customProps.spawnThingDef == null)
        {
            return;
        }

        var thing = parentPosition.GetFirstThing(parentMap, customProps.spawnThingDef);
        var existingThing = thing != null;
        if (thing == null)
        {
            thing = ThingMaker.MakeThing(customProps.spawnThingDef);
            GenPlace.TryPlaceThing(thing, parentPosition, parentMap, ThingPlaceMode.Direct);
        }

        if (thing is Building_FoamBlob blob)
        {
            if (customProps.numFoamBlobs > 1)
            {
                blob.AddSpreadingCharges((customProps.numFoamBlobs * stackCount) -
                                         (existingThing ? 0 : 1));
            }
        }
        else if (thing is GasCloud cloud && customProps.gasConcentration > 0)
        {
            cloud.ReceiveConcentration(customProps.gasConcentration * stackCount);
        }
    }

    public override void PostDestroy(DestroyMode mode, Map previousMap)
    {
        base.PostDestroy(mode, previousMap);
        if (previousMap != null && mode == DestroyMode.KillFinalize && customProps.breakSound != null)
        {
            customProps.breakSound.PlayOneShot(parent);
        }
    }
}
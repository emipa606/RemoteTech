using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RemoteTech;

/// <summary>
///     An explosive with a timer. Can be triggered silently, but will revert to the vanilla wick if it takes enough
///     damage.
///     Does not extend CompExplosive, because there is no good way to override some methods.
/// </summary>
public class CompCustomExplosive : ThingComp
{
    private bool detonated;

    protected Map parentMap;
    protected IntVec3 parentPosition;
    private bool wickIsSilent;
    private Sustainer wickSoundSustainer;
    private bool wickStarted;
    private int wickTicksLeft;
    private int wickTotalTicks;

    private CompProperties_Explosive ExplosiveProps => (CompProperties_Explosive)props;

    public int WickTotalTicks => wickTotalTicks;

    public int WickTicksLeft => wickTicksLeft;

    private int StartWickThreshold =>
        Mathf.RoundToInt(ExplosiveProps.startWickHitPointsPercent * parent.MaxHitPoints);

    public bool WickStarted => wickStarted;

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        // cache map and position to allow charges destroyed in mass explosions to still be effective
        base.PostSpawnSetup(respawningAfterLoad);
        parentMap = parent.Map;
        parentPosition = parent.Position;
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref wickStarted, "wickStarted");
        Scribe_Values.Look(ref wickTicksLeft, "wickTicksLeft");
        Scribe_Values.Look(ref wickTotalTicks, "wickTotalTicks");
        Scribe_Values.Look(ref wickIsSilent, "wickIsSilent");
    }

    public override void CompTick()
    {
        if (!wickStarted)
        {
            return;
        }

        if (wickSoundSustainer == null)
        {
            if (!wickIsSilent)
            {
                StartWickSustainer();
            }
        }
        else
        {
            wickSoundSustainer.Maintain();
        }

        wickTicksLeft--;
        if (wickTicksLeft <= 0)
        {
            Detonate();
        }
    }

    private void StartWickSustainer()
    {
        SoundDefOf.MetalHitImportant.PlayOneShot(parent);
        var info = SoundInfo.InMap(parent, MaintenanceType.PerTick);
        wickSoundSustainer = SoundDefOf.HissSmall.TrySpawnSustainer(info);
    }

    public override void PostDraw()
    {
        if (wickStarted && !wickIsSilent)
        {
            parent.Map.overlayDrawer.DrawOverlay(parent, OverlayTypes.BurningWick);
        }
    }

    public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
    {
        absorbed = false;
        if (dinfo.Def.ExternalViolenceFor(parent) && dinfo.Amount >= parent.HitPoints)
        {
            Detonate();
            if (parent.Destroyed)
            {
                absorbed = true;
            }
        }
        else
        {
            switch (wickStarted)
            {
                case true when dinfo.Def == DamageDefOf.Stun || wickIsSilent && dinfo.Def == DamageDefOf.EMP:
                    // silent wick can be stopped by EMP
                    StopWick();
                    break;
                case false when StartWickThreshold != 0 && parent.HitPoints <= StartWickThreshold &&
                                dinfo.Def.ExternalViolenceFor(parent):
                    StartWick(false);
                    break;
            }
        }
    }

    public void StartWick(bool silent)
    {
        if (wickStarted && !silent)
        {
            wickIsSilent = false;
        }

        if (wickStarted)
        {
            return;
        }

        wickIsSilent = silent;
        wickStarted = true;
        wickTotalTicks = wickTicksLeft = ExplosiveProps.wickTicks.RandomInRange;
        if (ExplosiveProps.explosiveDamageType != null)
        {
            GenExplosion.NotifyNearbyPawnsOfDangerousExplosive(parent, ExplosiveProps.explosiveDamageType);
        }
    }

    public void StopWick()
    {
        wickStarted = false;
    }

    protected virtual void Detonate()
    {
        if (detonated)
        {
            return;
        }

        detonated = true;
        if (!parent.Destroyed)
        {
            parent.Destroy(DestroyMode.KillFinalize);
        }

        var exProps = ExplosiveProps;
        if (exProps.explosiveDamageType == null || !(exProps.explosiveRadius > 0f))
        {
            return;
        }

        var radius = exProps.explosiveRadius;
        if (parent.stackCount > 1 && exProps.explosiveExpandPerStackcount > 0f)
        {
            radius += Mathf.Sqrt((parent.stackCount - 1) * exProps.explosiveExpandPerStackcount);
        }

        GenExplosion.DoExplosion(parentPosition, parentMap, radius, exProps.explosiveDamageType, parent);
    }
}
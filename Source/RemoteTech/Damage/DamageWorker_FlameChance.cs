using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RemoteTech;

/// <summary>
///     Like the Flame damage worker, but makes a roll against the chance defined in the def, to see if it should crate
///     fire.
/// </summary>
public class DamageWorker_FlameChance : DamageWorker_AddInjury
{
    public override DamageResult Apply(DamageInfo dinfo, Thing thing)
    {
        if (!ShouldCreateFire())
        {
            return base.Apply(dinfo, thing);
        }

        if (!dinfo.InstantPermanentInjury)
        {
            thing.TryAttachFire(Rand.Range(0.15f, 0.25f), null);
        }

        if (thing is Pawn pawn && pawn.Faction == Faction.OfPlayer)
        {
            Find.TickManager.slower.SignalForceNormalSpeedShort();
        }

        return base.Apply(dinfo, thing);
    }

    public override void ExplosionAffectCell(Explosion explosion, IntVec3 c, List<Thing> damagedThings,
        List<Thing> ignoredThings, bool canThrowMotes)
    {
        base.ExplosionAffectCell(explosion, c, damagedThings, ignoredThings, canThrowMotes);
        if (ShouldCreateFire())
        {
            FireUtility.TryStartFireIn(c, explosion.Map, Rand.Range(0.2f, 0.6f), null);
        }
    }

    private bool ShouldCreateFire()
    {
        const float defaultFlameChance = .5f;
        var chanceDef = def as FlameChanceDamageDef;
        return Rand.Range(0f, 1f) < (chanceDef?.flameChance ?? defaultFlameChance);
    }
}
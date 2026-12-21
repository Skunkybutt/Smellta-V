using System.Numerics;
using Content.Server.Body.Systems;
using Content.Shared.Damage;
using Content.Shared.Damage.Systems;
using Content.Shared._DV.Psionics.Components.PsionicPowers;
using Content.Shared._DV.Psionics.Events.PowerActionEvents;
using Content.Shared._DV.Psionics.Systems.PsionicPowers;
using Content.Shared.Body.Components;
using Content.Shared.Mindshield.Components;
using Content.Shared.Popups;
using Content.Shared.Storage.Components;
using Robust.Shared.Timing;

namespace Content.Server._DV.Psionics.Systems.PsionicPowers;

public sealed partial class TelegnosisPowerSystem : SharedTelegnosisPowerSystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private SharedMindSwapPowerSystem _mindSwap = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private DamageableSystem _damageable = default!;

    // This needs to be here on serverside, because mindswap CANNOT be predicted.
    // The logic for transferring minds is server-side only. If we don't put this here, it'll look bad for the person.
    protected override void OnPowerUsed(Entity<TelegnosisPowerComponent> psionic, ref TelegnosisPowerActionEvent args)
    {
        // TODO: Fix this. MindSwapSystem cannot handle popups when called from serverside while the performer is the cause.
        if (HasComp<MindShieldComponent>(psionic))
        {
            Popup.PopupEntity(Loc.GetString("psionic-power-mindswap-own-mindshield"), psionic, psionic, PopupType.SmallCaution);
            return;
        }

        var projection = Spawn(psionic.Comp.Prototype, Transform(psionic).Coordinates);

        _transform.AttachToGridOrMap(projection);
        if (!_mindSwap.SwapMinds(args.Performer, projection))
        {
            // If swap didn't work out, delete the spawned projection.
            QueueDel(projection);
            return;
        }

        AfterPowerUsed(psionic, args.Performer);
    }
    
    public override void Update(float frameTime) // This is called every frame
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<TelegnosisPowerComponent>();
        var curTime =_timing.CurTime;

        while (query.MoveNext(out var uid, out var comp))
        {
            if (comp.NextDamageTime > curTime)
                continue;
            
            comp.NextDamageTime = curTime + comp.DamageInterval;

            CheckDamage(uid, comp);
        }
    }

    private void CheckDamage(EntityUid uid, TelegnosisPowerComponent comp) //Runs and checks if they should take damage.
    {
        var sensorUid = GetCasterProjection((uid, comp));
        if (sensorUid == default)
            return;
        // Determine the distance to the sensor, this will be used to calculate the damage applied to the telegnosis user.
        var sensorPosition = _transform.GetWorldPosition(sensorUid);
        var projectionPosition = _transform.GetWorldPosition(uid);
        var distance = Vector2.Distance(sensorPosition, projectionPosition);

        if (distance >=7f) //Gives user a small area they can be in before they start taking damage.
            {
                var adjustedDistance = Math.Clamp(distance - 7f, 0f, 40f); //calculates distance outside of grace area (7 tiles around user) and clamps it to a max of 40 tiles

                var finalMultiplier = adjustedDistance * comp.DamageMultiplier; //multiplies adjusted distance by the damage multiplier to find out the final multiplier for damage

                var calculatedDamage =  finalMultiplier * comp.BaseDamage; //multiplies the final multiplier by the base soul damage to find out how much damage should be applied to the user
            
                _damageable.TryChangeDamage(uid, calculatedDamage, true, false); //applies the damage to the user
            }
    }
}

using Content.Shared._DV.Psionics.Systems.PsionicPowers;
using Content.Shared.Damage;
using Content.Shared.Damage.Systems;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._DV.Psionics.Components.PsionicPowers;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, Access(typeof(SharedTelegnosisPowerSystem))]
public sealed partial class TelegnosisPowerComponent : BasePsionicPowerComponent
{
    public override EntProtoId ActionProtoId { get; set; } = "ActionTelegnosis";

    public override string PowerName { get; set; } = "psionic-power-name-telegnosis";

    public override int MinGlimmerChanged { get; set; } = 5;

    public override int MaxGlimmerChanged { get; set; } = 25;

    /// <summary>
    /// The mob prototype that will be used to telegnosis.
    /// </summary>
    [DataField]
    public EntProtoId Prototype = "MobObserverTelegnostic";

    [DataField]
    public DamageSpecifier BaseDamage  = new() //Base damage that will be applied to the user while telegnosis is active
    { 
        DamageDict = new() {
            { "Soul", 2.5 }
        }
    };

    [DataField]
    public TimeSpan NextDamageTime = TimeSpan.Zero;

    [DataField]
    public TimeSpan DamageInterval = TimeSpan.FromSeconds(10); //User will be damaged every 10 seconds

    [DataField]
    public float DamageMultiplier = 0.5f; //Multuiplier for soul damage based on distance of projection from user, will be (0.5 * Distance) * BaseDamage 
}

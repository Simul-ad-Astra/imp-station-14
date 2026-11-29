using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;
using Content.Shared.Chemistry.Reagent;
using Content.Shared.Chemistry.Components;
using Robust.Shared.Prototypes;
using Content.Shared.FixedPoint;

namespace Content.Shared._Impstation.StatusEffectNew.Components;

/// <summary>
/// Status Effect that repeatedly injects the entity with a certain reagent after a set amount of time.
/// </summary>
[RegisterComponent, NetworkedComponent]
[AutoGenerateComponentState(fieldDeltas: true), AutoGenerateComponentPause]
[Access(typeof(RepeatedInjectionSystem))]
public sealed partial class RepeatedInjectionStatusEffectComponent : Component
{
    /// <summary>
    ///     The reagent to be injected.
    /// </summary>
    [DataField, AutoNetworkedField]
    public ProtoId<ReagentPrototype> ReagentId = new();

    /// <summary>
    ///     The amount of reagent to be injected.
    /// </summary>
    [DataField, AutoNetworkedField]
    public FixedPoint2 Amount = 25;

    /// <summary>
    /// The time between injections of the reagent.
    /// </summary>
    [DataField(required: true), AutoNetworkedField]
    public TimeSpan TimeBetweenInjections;

    /// <summary>
    /// When the next injection happens.
    /// </summary>
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer))]
    [AutoNetworkedField, AutoPausedField]
    public TimeSpan NextInjectionTime = TimeSpan.Zero;
}

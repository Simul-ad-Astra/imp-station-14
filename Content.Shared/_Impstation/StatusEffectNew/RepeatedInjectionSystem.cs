using Content.Shared._Impstation.StatusEffectNew.Components;
using Content.Shared.StatusEffectNew;
using Content.Shared.StatusEffectNew.Components;
using Robust.Shared.Timing;
using Content.Shared.Chemistry.Reagent;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Chemistry.Components;
using Content.Shared.Body.Components;

namespace Content.Shared._Impstation.StatusEffectNew;

// <summary>
// Repeatedly injects entities with a certain reagent after set amount of time
// </summary>
public abstract class RepeatedInjectionSystem : EntitySystem
{
    [Dependency] private readonly StatusEffectsSystem _statusEffects = default!; // for status effect
    [Dependency] private readonly IGameTiming _timing = default!; // for the timing in between injections
    [Dependency] private readonly SharedSolutionContainerSystem _solutionContainer = default!; // for the bloodstream solution container of the entity

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RepeatedInjectionStatusEffectComponent, StatusEffectAppliedEvent>(OnStatusEffectApplied);
    }

    private void OnStatusEffectApplied(Entity<RepeatedInjectionStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        ent.Comp.NextInjectionTime = _timing.CurTime + ent.Comp.TimeBetweenInjections; // set the timing for the first injection after the status effect is applied
        DirtyField(ent, ent.Comp, nameof(ent.Comp.NextInjectionTime)); // sends the client the updated field
    } // god I don't know what I'm doing lmao

    public override void Update(float frameTime) // redo all this shit to differenciate the status effect entity from the target entity
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<RepeatedInjectionStatusEffectComponent, StatusEffectComponent>(); // grab all entities with the component
        while (query.MoveNext(out var statusEnt, out var repeatedInject, out var statusComp)) // iterate over each entity
        {
            if (statusComp.AppliedTo == null) // if the status effect isn't applied to anything
                continue; // skip this entity

            if (repeatedInject.NextInjectionTime > _timing.CurTime) // only move on if enough time has passed
                continue;

            if (!TryComp<BloodstreamComponent>(statusComp.AppliedTo, out var bloodstreamComp)) // grab the target entity's bloodstream comp, if it doesn't have it:
                continue; // skip this entity

            if (!_solutionContainer.TryGetInjectableSolution(statusComp.AppliedTo.Value, out var injectableSolutionComp, out var injectSolution)) // get the target entity's solution to be injected into, if it doesn't have one:
                continue; // skip this entity. this should never trigger if the entity has a bloodstream I think

            Solution inject = new([new(repeatedInject.ReagentId, repeatedInject.Amount)]);

            _solutionContainer.Inject(statusComp.AppliedTo.Value, injectableSolutionComp.Value, inject);
        }
    }
}

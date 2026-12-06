# Ability targeting strategies

Targeting is selected in the `AbilityDefinition` asset. There is exactly one selected
strategy per ability; no targeting MonoBehaviours, provider lists, filter lists, selector
lists, or manual component registration are required.

## Configure in the Inspector

1. Open an `AbilityDefinition` asset.
2. Expand the **Targeting** phase.
3. Select one strategy in the polymorphic `Targeting` field.
4. Configure that strategy's own fields.
5. Press Play and activate the ability.

The strategy owns the complete targeting lifecycle:

- `CreateTargetingData`: creates a fresh runtime data object for each ability activation.
- `UpdateTargetingData`: updates the data while the targeting phase is active.
- `ShouldExitPhase`: defines when the targeting phase ends.
- `OnAnimationEvent`: optional animation-event integration.

The shared targeting runtime only invokes these methods and transitions to the Casting phase
when the strategy reports that it is finished. It does not know how targets are acquired.

## Included strategies

### RaycastTargetingStrategy

Continuously raycasts from the caster's forward/aim direction. Configurable origin offset,
distance, target layers, trigger handling, and collider-to-GameObject resolution.
By default, the phase exits when a target is acquired. Disable **Exit When Target Acquired**
to wait for `ConfirmTargeting()`.

### SphereTargetingStrategy

Collects all colliders within the configured radius around the caster or aim position.
Configurable radius, layer mask, offset, and trigger handling. By default, the phase exits
after its first scan. It can instead wait for a target or an explicit confirmation.

### ManualTargetingStrategy

Uses the externally supplied candidate list and keeps the phase active until
`ConfirmTargeting()` is called. Useful when the project has its own lock-on, cursor,
or target-selection UI.

## Runtime input (optional)

Strategies that use an external aim point can receive one through the ability runtime:

```csharp
abilityRuntime.SetAim(aimPoint, aimDirection);
abilityRuntime.TryStart(out string error);
```

For manual confirmation:

```csharp
abilityRuntime.SetCandidateTargets(candidates);
abilityRuntime.ConfirmTargeting();
```

The result is available through `abilityRuntime.TargetingData.Targets` and
`abilityRuntime.TargetingData.PrimaryTarget`.

## Add a project-specific strategy

Derive one serializable class from `AbilityTargetingStrategy` and implement the three
required lifecycle methods:

```csharp
[Serializable]
public sealed class MyTargetingStrategy : AbilityTargetingStrategy
{
    public override AbilityTargetingData CreateTargetingData(AbilityContext context)
    {
        return new AbilityTargetingData(context.Caster);
    }

    public override void UpdateTargetingData(
        AbilityContext context,
        AbilityTargetingData data,
        float deltaTime)
    {
        // Update data using your own game rules or world query.
    }

    public override bool ShouldExitPhase(AbilityContext context, AbilityTargetingData data)
    {
        return data.IsConfirmed;
    }
}
```

Select this class in the `Targeting` field of the `AbilityDefinition` asset. The strategy
can also return a custom subclass of `AbilityTargetingData` when it needs extra runtime state.

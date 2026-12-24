# Ability Targeting

The phase graph remains fixed:

    Warmup -> Targeting -> Casting -> Release -> Finalize

Configure a strategy in the Targeting phase. A phase with no target selection uses NoTargetingStrategyDefinition and follows the normal AbilityStateData exit rule. Set Duration to zero for an immediate transition.

## Available strategies

- NoTargetingStrategyDefinition: does not create TargetingData.
- SelfTargetingStrategyDefinition: immediately returns the caster as the only target.
- ExternalTargetingStrategyDefinition: waits for targeting data supplied by game code or AI.
- SelectedTargetingStrategyDefinition: resolves the currently selected GameObject after confirmation.
- RaycastTargetingStrategyDefinition: raycasts the current aim ray and returns the hit object, point, and normal after confirmation.
- PlanePlacementTargetingStrategyDefinition: intersects the current aim ray with a configurable world-space plane and returns a point placement with an empty target list after confirmation.

## Player input

The runtime does not read UnityEngine.Input, access Camera.main, or depend on a particular input package. The controller submits input directly to AbilityRuntime while IsTargeting is true:

    abilityRuntime.TrySetTargetingAimRay(camera.ScreenPointToRay(Input.mousePosition));
    abilityRuntime.ConfirmTargeting();

Update the aim ray every frame. Call ConfirmTargeting only on the confirmation action (for example, GetKeyDown or an Input System performed event). Confirmation is one-shot: it is consumed on the next AbilityRuntime.Update. An invalid ray or missing selected target does not advance the phase; TargetingError explains why, and the next confirmation can retry.

TryCancelTargeting cancels the active ability only when the Targeting phase is configured as cancelable.

ExampleAbilityController includes a legacy Input Manager implementation: the assigned targeting camera (or Camera.main) supplies the ray, the left mouse button confirms, and Escape attempts to cancel. Replace that input section with your project's Input System callbacks as needed.

## AI input

An AI can submit the same ray and confirmation commands without a player input provider:

    abilityRuntime.TrySetTargetingAimRay(new Ray(sensor.position, aimDirection));
    abilityRuntime.ConfirmTargeting();

For a selected GameObject:

    abilityRuntime.TrySetTargetingTarget(target);
    abilityRuntime.ConfirmTargeting();

For an AI that already has a resolved target, set the data before activation or while the ability is in its Targeting phase, and select ExternalTargetingStrategyDefinition. During an active execution, only ExternalTargetingStrategyDefinition accepts SetTargetingData; confirmation-driven strategies resolve their own fresh result and discard data left over from earlier activations:

    abilityRuntime.SetTargetingData(new AbilityTargetingData
    {
        Position = destination,
        Normal = surfaceNormal,
        Targets = new List<GameObject> { target }
    });

Targeting data is copied into the execution context when supplied, including a copy of the target list. Each activation gets a fresh context and state machine; spawned AbilityObjects retain the context from the activation that created them. AbilityObject initialization with the Time option is timed from that individual object's spawn and continues independently of the ability phase.

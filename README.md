# UnityAbilities

A data-driven ability runtime for Unity. Ability assets describe phase data and module definitions; runtime instances own their phase state machines, modules and spawned objects.

## Runtime flow

An active ability follows:

`Warmup -> Targeting -> Casting -> Release -> Finalize -> Completed`

A passive ability follows:

`Warmup -> Targeting -> Casting -> Release -> Targeting ...`

Each phase is created from its phase factory. A phase transition exits and disposes the previous phase, then enters the next one. A phase transition is not an ability completion and does not start cooldown. The state machine raises one terminal result when the ability ends:

- `Completed`: normal completion; starts cooldown.
- `Canceled`: user cancellation; does not start cooldown.
- `Interrupted`: external interruption; starts cooldown.
- `Failed`: configuration or runtime failure; does not start cooldown.

Cancellation and interruption are controlled independently by `CanBeCanceled` and `CanBeInterrupted` on the active phase. A request that is not permitted is ignored.

## Ownership and update contract

The game-side controller owns each `AbilityRuntime`. It must call `Update()` once per frame and forward relevant Animator events through `OnAnimationEvent(string)`. Dispose runtimes when their owner is destroyed.

A runtime ability owns its active state machine. The state machine owns the current phase. A phase owns the runtime modules it creates. An `AbilityObject` owns its object-module runtimes. Exiting or disposing an owner releases the resources owned by that scope.

Objects spawned with `SpawnLifetimeType.State` are destroyed when their spawning phase exits. Detached objects follow their configured lifetime. Ability-object initialization triggers are evaluated independently for every spawned instance.

## Extending the system

### Add a phase strategy

1. Derive a serializable factory from `AbilityStateStrategyFactory`.
2. Implement `Create(AbilityContext)` and return a runtime strategy.
3. Derive the runtime from `AbilityStateStrategyRuntime`.
4. Implement `TransitionRules()`. For `ExitType.Custom`, override `CustomExitRules()`.
5. Override `ValidationError` on the factory to validate serialized data before an ability starts.

Use `TransitionTo(nextFactory)` to move to the next phase. Do not call `Complete()` for an ordinary phase transition.

### Add an ability module

1. Derive a serializable definition from `ModuleDefinition`.
2. Validate its serialized data through `ValidationError`.
3. Implement `Create(AbilityContext)` and return a `ModuleRuntime`.
4. Put one-shot work in `Execute()`; use the trigger configuration for phase entry, phase exit, elapsed time or animation events.
5. Release subscriptions and owned resources in `Dispose()`. Base module disposal exits an entered module.

### Add an ability-object module

Derive from `AbilityObjectModuleDefinition` and `AbilityObjectModuleRuntime`. Implement the required update/physics/trigger callbacks. Validate component requirements when creating the runtime. The owning `AbilityObject` disposes its modules when destroyed and destroys itself if a module throws during an update callback.

## Configuration validation

Call `AbilityDefinition.Validate()` for editor tooling or `TryValidate(out string error)` before starting an ability. Required phases, phase exit conditions, module trigger data and built-in module configuration are validated. Invalid runtime dependencies (for example a required Rigidbody missing from a spawned prefab) fail explicitly when the runtime is created.

Custom factories and module definitions should override `ValidationError` so their configuration can be checked before activation.

## Integration notes

The runtime currently uses Unity APIs and project-provided `LOGIYGames.Timers` and `Alchemy.Inspector` dependencies. Animator events must be forwarded by the game integration. The ability runtime does not own player input, target selection, movement blocking application or global cooldown UI; those remain responsibilities of the host game.

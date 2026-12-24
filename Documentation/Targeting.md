# Ability Targeting

The ability phase graph remains fixed:

\`Warmup -> Targeting -> Casting -> Release -> Finalize\`

Configure the strategy in the \`Targeting\` phase. A phase with no actual target selection uses \`NoTargetingStrategyDefinition\` and keeps the normal \`AbilityStateData\` exit policy. Set \`Duration = 0\` for an immediate transition.

## Strategies

- \`NoTargetingStrategyDefinition\`: clears targeting data and does not create new data.
- \`SelfTargetingStrategyDefinition\`: returns the caster as the only target.
- \`ExternalTargetingStrategyDefinition\`: waits for data supplied by game code or AI.
- \`SelectedTargetingStrategyDefinition\`: uses a selected GameObject from the input provider after confirmation.
- \`RaycastTargetingStrategyDefinition\`: raycasts the supplied aim ray and returns the hit object, point, and normal.
- \`PlanePlacementTargetingStrategyDefinition\`: intersects the supplied ray with a configurable world-space plane and returns a point placement with an empty target list.

## Player and AI input

The runtime does not read \`UnityEngine.Input\`, cameras, or project-specific input packages. Implement \`IAbilityTargetingInputProvider\` to supply an aim ray, selected GameObject, and one-shot confirmation. A player implementation can read camera/input systems; an AI implementation can provide rays from perception/planning.

The included \`AbilityTargetingInputBuffer\` is a small adapter:

\`\`\`csharp
var input = new AbilityTargetingInputBuffer();
abilityRuntime.SetTargetingInputProvider(input);

input.SetAimRay(new Ray(sensor.position, aimDirection));
input.Confirm();

abilityRuntime.TryStart(out string error);
\`\`\`

Update the buffer from the AI planner each frame, then call \`Confirm()\` when the selected point/target is ready. Feed the input buffer from Unity's main thread.

An AI that already has a resolved target can bypass ray/selection input:

\`\`\`csharp
abilityRuntime.SetTargetingData(new AbilityTargetingData
{
    Position = destination,
    Normal = surfaceNormal,
    Targets = new List<GameObject> { target }
});

abilityRuntime.TryStart(out string error);
\`\`\`

Select \`ExternalTargetingStrategyDefinition\` for this path. Targeting data is copied into the execution context when supplied, including a copy of the target list. Each activation gets a fresh context and state machine; spawned AbilityObjects retain the context from the activation that created them.

# Ability Targeting Strategies

The \`AbilityDefinition\` still uses the existing fixed phase sequence:

\`Warmup -> Targeting -> Casting -> Release -> Finalize\`

The Targeting phase is configured through \`AbilityTargetingFactory.TargetingStrategy\`.
The phase graph is intentionally unchanged.

## Available strategies

- \`NoTargetingStrategyDefinition\`: does not create \`TargetingData\`. The phase follows its regular exit rule; set the phase duration to \`0\` for an immediate transition.
- \`SelfTargetingStrategyDefinition\`: immediately targets the caster. \`Targets\` contains the caster, while \`Position\` and \`Normal\` come from its transform.
- \`ExternalTargetingStrategyDefinition\`: waits for targeting data to be supplied by gameplay code or AI.
- \`SelectedTargetingStrategyDefinition\`: resolves the selected GameObject from an input provider after confirmation.
- \`RaycastTargetingStrategyDefinition\`: raycasts using the current aim ray and resolves the hit GameObject after confirmation.
- \`PlanePlacementTargetingStrategyDefinition\`: intersects the current aim ray with a configurable world-space plane and returns a point placement. \`Targets\` is an empty list.

## Input and AI integration

The runtime does not read \`UnityEngine.Input\`, a camera, or any particular player-input package.
The game supplies an \`IAbilityTargetingInputProvider\` implementation:

\`\`\`csharp
public interface IAbilityTargetingInputProvider
{
    bool TryGetAimRay(GameObject caster, out Ray ray);
    bool TryGetSelectedTarget(GameObject caster, out GameObject target);
    bool ConsumeConfirmation();
}
\`\`\`

Attach a provider to an ability runtime before starting it:

\`\`\`csharp
var input = new AbilityTargetingInputBuffer();
abilityRuntime.SetTargetingInputProvider(input);

input.SetAimRay(new Ray(botEye.position, aimDirection));
input.Confirm();

abilityRuntime.TryStart(out string error);
\`\`\`

For AI, update the ray/selected target from its perception or planner and call \`Confirm()\` when the choice is ready. \`ConsumeConfirmation()\` is one-shot, so a confirmation cannot accidentally complete a second targeting operation.

An AI that already has a resolved target can bypass ray/selection input entirely:

\`\`\`csharp
abilityRuntime.SetTargetingData(new AbilityTargetingData
{
    Position = destination,
    Normal = surfaceNormal,
    Targets = new List<GameObject> { target }
});

abilityRuntime.TryStart(out string error);
\`\`\`

In that case select \`ExternalTargetingStrategyDefinition\`. Data supplied before activation is copied into that activation's context. Each new ability activation receives a new \`AbilityContext\`, so previously spawned AbilityObjects continue to use the data from the activation that created them.

\`PlanePlacementTargetingStrategyDefinition\` uses the same provider as the raycast strategy. The provider may return a ray from a player camera, an AI sensor, or another project-specific aiming system.

using UnityEngine;

namespace LOGIYGames.Abilities
{
    [CreateAssetMenu(fileName = "_Ability", menuName = "LOGIYGames/Abilities/Ability")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        public AbilityData AbilityData;

        [SerializeReference] public AbilityWarmupStateStrategyDefinition Warmup = new();
        [SerializeReference] public AbilityTargetingStateStrategyDefinition Targeting = new();
        [SerializeReference] public AbilityTargetingStrategyDefinition TargetingStrategy = new SelfTargetingDefinition();
        [SerializeReference] public AbilityCastingStateStrategyDefinition Casting = new();
        [SerializeReference] public AbilityReleaseStateStrategyDefinition Release = new();
        [SerializeReference] public AbilityFinalizeStateStrategyDefinition Finalize = new();
    }
}

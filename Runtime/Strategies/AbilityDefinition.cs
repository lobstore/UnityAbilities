using UnityEngine;

namespace LOGIYGames.Abilities
{
    [CreateAssetMenu(fileName = "_Ability", menuName = "LOGIYGames/Abilities/Ability")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        public AbilityData AbilityData;

        [SerializeReference] public AbilityWarmupStateStrategyDefinition Warmup;
        [SerializeReference] public AbilityTargetingStateStrategyDefinition Targeting;
        [SerializeReference] public AbilityCastingStateStrategyDefinition Casting;
        [SerializeReference] public AbilityReleaseStateStrategyDefinition Release;
        [SerializeReference] public AbilityFinalizeStateStrategyDefinition Finalize;

    }
}

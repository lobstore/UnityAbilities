using Alchemy.Inspector;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [CreateAssetMenu(fileName = "_Ability", menuName = "LOGIYGames/Abilities/Ability")]
    public class AbilityDefinition : ScriptableObject
    {
        [Title("Data")]
        public AbilityData AbilityData;

        [TabGroup("Phases", nameof(Warmup))]
        [SerializeField] private AbilityWarmupStateStrategyFactory warmup;
        public AbilityWarmupStateStrategyFactory Warmup => warmup;

        [TabGroup("Phases", nameof(Targeting))]
        [SerializeReference] private AbilityTargetingStrategy targeting;
        public AbilityTargetingStrategy Targeting => targeting;

        [TabGroup("Phases", nameof(Casting))]
        [SerializeField] private AbilityCastingStateStrategyFactory casting;
        public AbilityCastingStateStrategyFactory Casting => casting;

        [TabGroup("Phases", nameof(Release))]
        [SerializeField] private AbilityReleaseStateStrategyFactory release;
        public AbilityReleaseStateStrategyFactory Release => release;

        [TabGroup("Phases", nameof(Finalize))]
        [SerializeField] private AbilityFinalizeStateStrategyFactory finalize;
        public AbilityFinalizeStateStrategyFactory Finalize => finalize;
    }
}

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

        public bool IsConfigurationValid(out string error)
        {
            if (Warmup == null) return Fail("Warmup strategy is not assigned.", out error);
            if (Targeting == null) return Fail("Targeting strategy is not assigned.", out error);
            if (Casting == null) return Fail("Casting strategy is not assigned.", out error);
            if (Release == null) return Fail("Release strategy is not assigned.", out error);
            if (!AbilityData.IsPassive && Finalize == null)
                return Fail("Finalize strategy is required for non-passive abilities.", out error);

            error = null;
            return true;
        }

        private static bool Fail(string message, out string error)
        {
            error = message;
            return false;
        }

        private void OnValidate()
        {
            AbilityData.Cooldown = Mathf.Max(0f, AbilityData.Cooldown);
        }
    }
}

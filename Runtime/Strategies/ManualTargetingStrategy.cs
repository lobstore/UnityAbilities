using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Keeps the targeting phase active until ConfirmTargeting is called.
    /// Useful for cursor, lock-on UI, or gamepad-driven target selection systems.
    /// </summary>
    [System.Serializable]
    public sealed class ManualTargetingStrategy : AbilityTargetingStrategy
    {
        public override AbilityTargetingData CreateTargetingData(AbilityContext context)
        {
            return CreateDefaultTargetingData(context);
        }

        public override void UpdateTargetingData(
            AbilityContext context,
            AbilityTargetingData data,
            float deltaTime)
        {
            if (data == null)
                return;

            List<GameObject> validCandidates = new List<GameObject>();
            if (data.CandidateTargets != null)
            {
                for (int i = 0; i < data.CandidateTargets.Count; i++)
                {
                    GameObject candidate = data.CandidateTargets[i];
                    if (candidate != null)
                        validCandidates.Add(candidate);
                }
            }

            data.SetResolvedTargets(validCandidates);
        }

        public override bool ShouldExitPhase(AbilityContext context, AbilityTargetingData data)
        {
            return data != null && data.IsConfirmed;
        }
    }
}

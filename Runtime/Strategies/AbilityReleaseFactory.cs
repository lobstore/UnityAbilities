using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityReleaseFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data;

        public override string ValidationError =>
            data == null ? "Release state data is not configured." : data.GetValidationError();

        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            if (data == null)
                throw new InvalidOperationException("Release state data is not configured.");

            return new AbilityReleaseRuntime(data, context);
        }
    }
}
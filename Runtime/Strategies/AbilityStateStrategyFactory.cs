using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityStateStrategyFactory
    {
        public abstract AbilityStateStrategyRuntime Create(AbilityContext context);
    }
}

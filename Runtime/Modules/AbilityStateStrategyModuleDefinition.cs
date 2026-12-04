using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityStateStrategyModuleDefinition
    {
        public abstract AbilityStateStrategyModuleRuntime Create(AbilityContext context);
    }
}

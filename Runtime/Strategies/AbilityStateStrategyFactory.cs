using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityStateStrategyFactory
    {
        /// <summary>
        /// Returns a validation message, or null when the factory is configured.
        /// Custom factories can override this without changing AbilityDefinition.
        /// </summary>
        public virtual string ValidationError => null;

        public abstract AbilityStateStrategyRuntime Create(AbilityContext context);
    }
}
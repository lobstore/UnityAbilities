using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityModuleDefinition
    {
        public abstract AbilityModuleRuntime Create(AbilityContext context);
    }
}

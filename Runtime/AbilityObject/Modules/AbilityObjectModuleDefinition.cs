using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityObjectModuleDefinition
    {
        public abstract AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject);
    }
}

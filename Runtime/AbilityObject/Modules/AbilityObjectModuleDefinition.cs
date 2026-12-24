using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityObjectModuleDefinition
    {
        public virtual string ValidationError => null;
        public abstract AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject);
    }
}
using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class ModuleDefinition
    {
        public virtual string ValidationError => null;
        public abstract ModuleRuntime Create(AbilityContext context);
    }
}
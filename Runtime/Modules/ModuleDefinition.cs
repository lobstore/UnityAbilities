using System;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class ModuleDefinition
    {
        public abstract ModuleRuntime Create(AbilityContext context);
    }
}

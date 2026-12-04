using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Shared runtime data for one ability instance.
    /// The fields remain public to keep the context easy to extend from game code.
    /// </summary>
    public sealed class AbilityContext
    {
        public AbilityDefinition AbilityDefinition;
        public AbilityStateMachine StateMachine;
        public GameObject Caster;
        public AbilityTargetingData TargetingData;

        public AbilityContext(AbilityDefinition abilityDefinition, GameObject caster)
        {
            AbilityDefinition = abilityDefinition;
            Caster = caster;
        }
    }

    public class AbilityTargetingData
    {
        public Vector3 Position;
        public Vector3 Direction;
        public List<GameObject> Targets;
    }

    [Serializable]
    public struct AbilityData
    {
        public string Name;
        public Sprite Icon;
        [TextArea] public string Description;
        [Min(0f)] public float Cooldown;
        public bool IsPassive;
    }
}

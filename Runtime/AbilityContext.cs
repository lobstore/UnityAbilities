using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Shared runtime data for one ability definition instance.
    /// </summary>
    public sealed class AbilityContext
    {
        public AbilityDefinition AbilityDefinition { get; private set; }
        public AbilityStateMachine StateMachine { get; private set; }
        public GameObject Caster { get; private set; }
        public AbilityTargetingData TargetingData { get; private set; }
        public IAbilityInputProvider InputProvider { get; private set; }

        public AbilityContext(
            AbilityDefinition abilityDefinition,
            GameObject caster,
            AbilityStateMachine stateMachine,
            AbilityTargetingData targetingData = null,
            IAbilityInputProvider inputProvider = null)
        {
            AbilityDefinition = abilityDefinition;
            Caster = caster;
            StateMachine = stateMachine;
            TargetingData = targetingData;
            InputProvider = inputProvider;
        }

        public void SetTargetingData(AbilityTargetingData targetingData)
        {
            TargetingData = targetingData;
        }

        public void SetInputProvider(IAbilityInputProvider inputProvider)
        {
            InputProvider = inputProvider;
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

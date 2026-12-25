using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public sealed class AbilityContext
    {
        public AbilityDefinition AbilityDefinition { get; }
        public AbilityStateMachine StateMachine { get; }
        public GameObject Caster { get; }
        public AbilityTargetingData TargetingData { get; private set; }
        public Animator Animator { get; }

        public AbilityContext(
            AbilityDefinition abilityDefinition,
            GameObject caster,
            AbilityStateMachine stateMachine,
            Animator animator = null,
            AbilityTargetingData targetingData = null)
        {
            AbilityDefinition = abilityDefinition ?? throw new ArgumentNullException(nameof(abilityDefinition));
            Caster = caster != null ? caster : throw new ArgumentNullException(nameof(caster));
            StateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
            Animator = animator;
            TargetingData = targetingData;
        }

        public void SetTargetingData(AbilityTargetingData targetingData)
        {
            TargetingData = targetingData;
        }
    }

    public class AbilityTargetingData
    {
        public Vector3 Position;
        public List<GameObject> Targets = new List<GameObject>();
    }
}
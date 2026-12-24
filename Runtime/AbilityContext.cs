using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Shared runtime data for one abilityDefinition instances.
    /// The fields remain public to keep the context easy to extend from game code.
    /// </summary>
    public sealed class AbilityContext
    {
        public AbilityDefinition AbilityDefinition { get; private set; }
        public AbilityStateMachine StateMachine { get; private set; }
        public GameObject Caster { get; private set; }
        public AbilityTargetingData TargetingData { get; private set; }
        public Animator Animator { get; private set; }
        public AbilityContext(
            AbilityDefinition abilityDefinition,
            GameObject caster,
            AbilityStateMachine stateMachine,
            Animator animator = null,
            AbilityTargetingData targetingData = null
            )
        {
            AbilityDefinition = abilityDefinition;
            Caster = caster;
            StateMachine = stateMachine;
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
        public List<GameObject> Targets;
    }


}

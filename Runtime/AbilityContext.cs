using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Runtime data shared by all phases and modules of one ability instance.
    /// </summary>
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

        public void ResetTargetingData()
        {
            TargetingData = null;
        }
    }

    public class AbilityTargetingData
    {
        public Vector3 Position;
        public List<GameObject> Targets;

        public AbilityTargetingData()
        {
            Targets = new List<GameObject>();
        }

        public AbilityTargetingData(Vector3 position, IEnumerable<GameObject> targets = null)
        {
            Position = position;
            Targets = targets != null ? new List<GameObject>(targets) : new List<GameObject>();
        }
    }
}
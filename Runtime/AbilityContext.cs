using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Data shared by runtime objects created by one ability execution.
    /// A fresh context is created for every activation, so objects spawned by
    /// previous activations cannot observe targeting data from later activations.
    /// </summary>
    public sealed class AbilityContext
    {
        public AbilityDefinition AbilityDefinition { get; private set; }
        public AbilityStateMachine StateMachine { get; private set; }
        public GameObject Caster { get; private set; }
        public AbilityTargetingData TargetingData { get; private set; }
        public Animator Animator { get; private set; }
        public IAbilityTargetingInputProvider TargetingInputProvider { get; private set; }

        public AbilityContext(
            AbilityDefinition abilityDefinition,
            GameObject caster,
            AbilityStateMachine stateMachine,
            Animator animator = null,
            AbilityTargetingData targetingData = null,
            IAbilityTargetingInputProvider targetingInputProvider = null)
        {
            AbilityDefinition = abilityDefinition;
            Caster = caster;
            StateMachine = stateMachine;
            Animator = animator;
            TargetingData = targetingData != null ? targetingData.Copy() : null;
            TargetingInputProvider = targetingInputProvider;
        }

        public void SetTargetingData(AbilityTargetingData targetingData)
        {
            TargetingData = targetingData != null ? targetingData.Copy() : null;
        }

        public void SetTargetingInputProvider(IAbilityTargetingInputProvider inputProvider)
        {
            TargetingInputProvider = inputProvider;
        }
    }

    /// <summary>
    /// Resolved target data for one ability execution.
    /// Position and Normal are useful for world-space placement; Targets may be
    /// empty for point placement or contain one/many GameObjects.
    /// </summary>
    public class AbilityTargetingData
    {
        public Vector3 Position;
        public Vector3 Normal;
        public List<GameObject> Targets;

        public AbilityTargetingData Copy()
        {
            return new AbilityTargetingData
            {
                Position = Position,
                Normal = Normal,
                Targets = Targets != null ? new List<GameObject>(Targets) : null
            };
        }
    }
}

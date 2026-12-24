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
        public AbilityTargetingResult TargetingResult { get; private set; }
        public Animator Animator { get; private set; }
        public AbilityTargetingSession TargetingSession { get; } = new AbilityTargetingSession();

        public AbilityContext(
            AbilityDefinition abilityDefinition,
            GameObject caster,
            AbilityStateMachine stateMachine,
            Animator animator = null,
            AbilityTargetingData targetingData = null)
        {
            AbilityDefinition = abilityDefinition;
            Caster = caster;
            StateMachine = stateMachine;
            Animator = animator;
            SetTargetingData(targetingData);
        }

        /// <summary>
        /// Legacy data setter retained for existing game code and modules.
        /// The immutable result is updated at the same time.
        /// </summary>
        public void SetTargetingData(AbilityTargetingData targetingData)
        {
            TargetingData = targetingData != null ? targetingData.Copy() : null;
            TargetingResult = AbilityTargetingResult.FromAbilityTargetingData(TargetingData);
        }

        public void SetTargetingResult(AbilityTargetingResult targetingResult)
        {
            TargetingResult = targetingResult;
            TargetingData = targetingResult != null
                ? targetingResult.ToAbilityTargetingData()
                : null;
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

using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Input values resolved by an ability input provider for a single activation.
    /// Player providers can resolve these values using the camera; AI providers can
    /// supply world-space values directly without requiring a Camera.
    /// </summary>
    [Serializable]
    public struct AbilityTargetingInputData
    {
        public Vector3 Position;
        public Vector3 Direction;
    }

    /// <summary>
    /// Shared runtime data for one abilityDefinition instance.
    /// The fields remain public to keep the context easy to extend from game code.
    /// </summary>
    public sealed class AbilityContext
    {
        public AbilityDefinition AbilityDefinition { get; private set; }
        public AbilityStateMachine StateMachine { get; private set; }
        public GameObject Caster { get; private set; }
        public AbilityTargetingData TargetingData { get; private set; }
        public AbilityTargetingInputData TargetingInputData { get; private set; }
        public bool HasTargetingInputData { get; private set; }

        public AbilityContext(
            AbilityDefinition abilityDefinition,
            GameObject caster,
            AbilityStateMachine stateMachine,
            AbilityTargetingData targetingData = null
            )
        {
            AbilityDefinition = abilityDefinition;
            Caster = caster;
            StateMachine = stateMachine;
            TargetingData = targetingData;
        }

        public void SetTargetingData(AbilityTargetingData targetingData)
        {
            TargetingData = targetingData;
        }

        public void SetTargetingInputData(AbilityTargetingInputData targetingInputData)
        {
            TargetingInputData = targetingInputData;
            HasTargetingInputData = true;
        }

        public void ClearTargetingInputData()
        {
            TargetingInputData = default;
            HasTargetingInputData = false;
        }

        public AbilityTargetingData GetOrCreateTargetingData()
        {
            if (TargetingData == null)
                TargetingData = new AbilityTargetingData();

            return TargetingData;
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

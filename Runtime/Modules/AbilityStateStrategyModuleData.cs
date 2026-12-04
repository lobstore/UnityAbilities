using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityStateStrategyModuleTriggerData
    {
        public AbilityStateStrategyModuleTrigger TriggerType;

        [FormerlySerializedAs("triggerTime")]
        [Min(0f)] public float TriggerTime;

        public string AnimationEventName;

        public enum AbilityStateStrategyModuleTrigger
        {
            OnStrategyEnter,
            OnStrategyExit,
            OnTime,
            OnAnimationEvent
        }
    }
    [Serializable]
    public class AbilityStateStrategyModuleData
    {
        public AbilityStateStrategyModuleTriggerData triggerData;
    }
}

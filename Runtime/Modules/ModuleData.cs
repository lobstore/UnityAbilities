using Alchemy.Inspector;
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public class AbilityStateStrategyModuleTriggerData
    {
        public AbilityStateStrategyModuleTrigger TriggerType;

        [FormerlySerializedAs("triggerTime")]
        [ShowIf(nameof(IsTimeTrigger))]
        [Min(0f)]
        public float TriggerTime;

        [ShowIf(nameof(IsAnimationEventTrigger))]
        public string AnimationEventName;

        public enum AbilityStateStrategyModuleTrigger
        {
            OnStrategyEnter,
            OnStrategyExit,
            OnTime,
            OnAnimationEvent
        }

        private bool IsTimeTrigger() => TriggerType == AbilityStateStrategyModuleTrigger.OnTime;
        private bool IsAnimationEventTrigger() => TriggerType == AbilityStateStrategyModuleTrigger.OnAnimationEvent;
    }

    [Serializable]
    public class ModuleData
    {
        public AbilityStateStrategyModuleTriggerData baseData = new AbilityStateStrategyModuleTriggerData();
    }
}

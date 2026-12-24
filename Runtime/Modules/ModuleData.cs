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
        [ShowIf(nameof(IsTimeTrigger))] [Min(0f)] public float TriggerTime;

        [ShowIf(nameof(IsAnimationEventTrigger))] public string AnimationEventName;

        public enum AbilityStateStrategyModuleTrigger
        {
            OnStrategyEnter,
            OnStrategyExit,
            OnTime,
            OnAnimationEvent
        }

        public string GetValidationError()
        {
            if (!Enum.IsDefined(typeof(AbilityStateStrategyModuleTrigger), TriggerType))
                return "Module trigger type is invalid.";

            if (TriggerType == AbilityStateStrategyModuleTrigger.OnTime &&
                (float.IsNaN(TriggerTime) || float.IsInfinity(TriggerTime) || TriggerTime < 0f))
            {
                return "Module trigger time must be finite and non-negative.";
            }

            if (TriggerType == AbilityStateStrategyModuleTrigger.OnAnimationEvent &&
                string.IsNullOrWhiteSpace(AnimationEventName))
            {
                return "An animation event name is required for this module trigger.";
            }

            return null;
        }

        private bool IsTimeTrigger() => TriggerType == AbilityStateStrategyModuleTrigger.OnTime;
        private bool IsAnimationEventTrigger() => TriggerType == AbilityStateStrategyModuleTrigger.OnAnimationEvent;
    }

    [Serializable]
    public class ModuleData
    {
        public AbilityStateStrategyModuleTriggerData baseData;

        public string GetValidationError()
        {
            return baseData == null
                ? "Module trigger configuration is not configured."
                : baseData.GetValidationError();
        }
    }
}
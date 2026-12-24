using Alchemy.Inspector;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public class AbilityStateData
    {
        [SerializeField] public AbilityStateStrategyExitType ExitType;
        [ShowIf(nameof(IsTimed))] [Min(0f)] public float Duration;
        [ShowIf(nameof(IsAnimationEvent))] public string AnimationExitEvent;
        public bool CanBeCanceled;
        public bool CanBeInterrupted;
        public bool BlockMovement;

        [SerializeReference] public List<ModuleDefinition> Modules;

        public enum AbilityStateStrategyExitType
        {
            OnTime,
            OnAnimationEvent,
            Custom
        }

        public string GetValidationError()
        {
            if (!Enum.IsDefined(typeof(AbilityStateStrategyExitType), ExitType))
                return "Exit type is invalid.";

            switch (ExitType)
            {
                case AbilityStateStrategyExitType.OnTime:
                    if (float.IsNaN(Duration) || float.IsInfinity(Duration) || Duration < 0f)
                        return "Duration must be a finite, non-negative value.";
                    break;

                case AbilityStateStrategyExitType.OnAnimationEvent:
                    if (string.IsNullOrWhiteSpace(AnimationExitEvent))
                        return "An animation exit event name is required.";
                    break;

                case AbilityStateStrategyExitType.Custom:
                    // Custom strategy runtimes can implement CustomExitRules().
                    break;
            }

            if (Modules == null)
                return null;

            for (int i = 0; i < Modules.Count; i++)
            {
                ModuleDefinition module = Modules[i];
                if (module == null)
                    return $"Module at index {i} is not configured.";

                if (!string.IsNullOrWhiteSpace(module.ValidationError))
                    return $"Module '{module.GetType().Name}': {module.ValidationError}";
            }

            return null;
        }

        private bool IsTimed() => ExitType == AbilityStateStrategyExitType.OnTime;
        private bool IsAnimationEvent() => ExitType == AbilityStateStrategyExitType.OnAnimationEvent;
    }
}
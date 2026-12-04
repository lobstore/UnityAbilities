using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityStateStrategyData
    {
        public AbilityStateStrategyExitType ExitType;
        [Min(0f)] public float Duration;
        public string AnimationExitEvent;
        public bool CanBeCanceled;

        // Preserve values stored under the original misspelled field name.
        [FormerlySerializedAs("CanBeInerrupted")]
        public bool CanBeInterrupted;

        [SerializeReference]
        public List<AbilityStateStrategyModuleDefinition> Modules;

        public enum AbilityStateStrategyExitType
        {
            OnTime,
            OnAnimationEvent
        }
    }
}

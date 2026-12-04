using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityStateStrategyData
    {
        public AbilityStateStrategyExitType ExitType;
        [Min(0f)] public float Duration;
        public string AnimationExitEvent;
        public bool CanBeCanceled;
        public bool CanBeInterrupted;

        [SerializeReference]
        public List<AbilityModuleDefinition> Modules;

        public enum AbilityStateStrategyExitType
        {
            OnTime,
            OnAnimationEvent
        }
    }
}

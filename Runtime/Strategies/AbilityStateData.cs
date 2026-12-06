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
        #region InspectorHelpers
        private bool IsTimed() => ExitType == AbilityStateStrategyExitType.OnTime;
        private bool IsAnimationEvent() => ExitType == AbilityStateStrategyExitType.OnAnimationEvent;
        #endregion
    }
}

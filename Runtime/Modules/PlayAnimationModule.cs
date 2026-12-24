using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AnimationData
    {
        [Tooltip("Animator state name or full state path, for example Base Layer.Cast.")]
        public string AnimationName;
        [Min(0f)] public float TransitionTime;
        public bool ApplyRootMotion;
        [Min(0f)] public float MotionSpeed;
        [Min(0)] public int Layer;
    }

    [Serializable]
    public class PlayAnimationModuleData : ModuleData
    {
        public AnimationData animationData = new AnimationData
        {
            TransitionTime = 0.1f,
            MotionSpeed = 1f,
            Layer = 0
        };
    }

    [Serializable]
    public sealed class PlayAnimationModuleDefinition : ModuleDefinition
    {
        [SerializeField] private PlayAnimationModuleData Data;

        public override string ValidationError
        {
            get
            {
                if (Data == null)
                    return "Animation module data is not configured.";

                string triggerError = Data.GetValidationError();
                if (!string.IsNullOrEmpty(triggerError))
                    return triggerError;

                AnimationData animation = Data.animationData;
                if (string.IsNullOrWhiteSpace(animation.AnimationName))
                    return "Animator state name is required.";
                if (!IsFiniteNonNegative(animation.TransitionTime) ||
                    !IsFiniteNonNegative(animation.MotionSpeed))
                {
                    return "Animation transition time and motion speed must be finite and non-negative.";
                }
                if (animation.Layer < 0)
                    return "Animator layer cannot be negative.";

                return null;
            }
        }

        public override ModuleRuntime Create(AbilityContext context)
        {
            if (!string.IsNullOrEmpty(ValidationError))
                throw new InvalidOperationException(ValidationError);

            if (context.Animator == null)
                throw new InvalidOperationException(
                    $"Ability owner '{context.Caster.name}' has no Animator required by an animation module.");

            return new PlayAnimationModuleRuntime(context, Data);
        }

        private static bool IsFiniteNonNegative(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) && value >= 0f;
        }
    }

    public sealed class PlayAnimationModuleRuntime : ModuleRuntime
    {
        private readonly AnimationData _animationData;
        private readonly Animator _animator;
        private bool _originalApplyRootMotion;
        private float _originalMotionSpeed;
        private bool _settingsCaptured;

        public PlayAnimationModuleRuntime(AbilityContext context, PlayAnimationModuleData moduleData)
            : base(context, moduleData)
        {
            if (moduleData == null)
                throw new ArgumentNullException(nameof(moduleData));

            _animationData = moduleData.animationData;
            _animator = context.Animator
                ? context.Animator
                : throw new InvalidOperationException("An Animator is required to play an ability animation.");
        }

        protected override void Execute()
        {
            if (_animator == null)
                throw new InvalidOperationException("The ability Animator was destroyed before animation playback.");

            int layer = _animationData.Layer;
            if (layer >= _animator.layerCount)
                throw new InvalidOperationException(
                    $"Animator layer {layer} does not exist on '{_animator.name}'.");

            if (!HasConfiguredState(layer))
            {
                throw new InvalidOperationException(
                    $"Animator state '{_animationData.AnimationName}' was not found on layer '{_animator.GetLayerName(layer)}'.");
            }

            _originalApplyRootMotion = _animator.applyRootMotion;
            _originalMotionSpeed = _animator.speed;
            _settingsCaptured = true;

            _animator.applyRootMotion = _animationData.ApplyRootMotion;
            _animator.speed = _animationData.MotionSpeed;
            _animator.CrossFadeInFixedTime(
                _animationData.AnimationName,
                _animationData.TransitionTime,
                layer);
        }

        public override void Exit()
        {
            try
            {
                base.Exit();
            }
            finally
            {
                RestoreAnimatorSettings();
            }
        }

        public override void Dispose()
        {
            try
            {
                base.Dispose();
            }
            finally
            {
                RestoreAnimatorSettings();
            }
        }

        private bool HasConfiguredState(int layer)
        {
            int stateHash = Animator.StringToHash(_animationData.AnimationName);
            if (_animator.HasState(layer, stateHash))
                return true;

            // HasState expects a full-path hash on some Unity versions. Preserve
            // support for short state names accepted by CrossFadeInFixedTime.
            if (_animationData.AnimationName.IndexOf('.') >= 0)
                return false;

            string fullPath = _animator.GetLayerName(layer) + "." + _animationData.AnimationName;
            return _animator.HasState(layer, Animator.StringToHash(fullPath));
        }

        private void RestoreAnimatorSettings()
        {
            if (!_settingsCaptured)
                return;

            if (_animator != null)
            {
                _animator.applyRootMotion = _originalApplyRootMotion;
                _animator.speed = _originalMotionSpeed;
            }

            _settingsCaptured = false;
        }
    }
}
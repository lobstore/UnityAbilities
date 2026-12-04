using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AnimationData
    {
        [Tooltip("Animator state name or full state path, for example Base Layer.Cast.")]
        public string AnimationName;

        [Min(0f)]
        public float TransitionTime;

        public bool ApplyRootMotion;

        [Min(0f)]
        public float MotionSpeed;

        [Min(0)]
        public int Layer;
    }
    [Serializable]
    public class PlayAnimationStateStrategyModuleData : AbilityStateStrategyModuleData
    {
        public AnimationData animationData = new AnimationData
        {
            TransitionTime = 0.1f,
            MotionSpeed = 1f,
            Layer = 0
        };
    }

    [Serializable]
    public sealed class PlayAnimationModuleDefinition : AbilityStateStrategyModuleDefinition
    {
        [SerializeField] private PlayAnimationStateStrategyModuleData Data;

        public override AbilityStateStrategyModuleRuntime Create(AbilityContext context)
        {
            return new PlayAnimationModuleRuntime(context, Data);
        }
    }

    public sealed class PlayAnimationModuleRuntime : AbilityStateStrategyModuleRuntime
    {
        private readonly AnimationData _animationData;
        private Animator _animator;
        private bool _originalApplyRootMotion;
        private float _originalMotionSpeed;
        private bool _settingsCaptured;

        public PlayAnimationModuleRuntime(AbilityContext context, PlayAnimationStateStrategyModuleData moduleData) : base(context, moduleData)
        {
            _animationData = moduleData.animationData;
        }

        protected override void Execute()
        {
            if (Context.Caster == null || string.IsNullOrEmpty(_animationData.AnimationName))
                return;

            _animator = Context.Caster.GetComponent<Animator>();
            if (_animator == null)
                _animator = Context.Caster.GetComponentInChildren<Animator>();
            if (_animator == null)
                _animator = Context.Caster.GetComponentInParent<Animator>();

            if (_animator == null)
                return;

            int layer = Mathf.Max(0, _animationData.Layer);
            if (layer >= _animator.layerCount)
                return;

            _originalApplyRootMotion = _animator.applyRootMotion;
            _originalMotionSpeed = _animator.speed;
            _settingsCaptured = true;

            _animator.applyRootMotion = _animationData.ApplyRootMotion;
            _animator.speed = Mathf.Max(0f, _animationData.MotionSpeed);
            _animator.CrossFadeInFixedTime(
                _animationData.AnimationName,
                Mathf.Max(0f, _animationData.TransitionTime),
                layer);
        }

        public override void Exit()
        {
            base.Exit();
            RestoreAnimatorSettings();
        }

        private void RestoreAnimatorSettings()
        {
            if (!_settingsCaptured || _animator == null)
                return;

            _animator.applyRootMotion = _originalApplyRootMotion;
            _animator.speed = _originalMotionSpeed;
            _settingsCaptured = false;
        }
    }
}

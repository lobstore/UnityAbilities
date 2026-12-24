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
        [SerializeField] private PlayAnimationModuleData Data = new PlayAnimationModuleData();

        public override ModuleRuntime Create(AbilityContext context)
        {
            return new PlayAnimationModuleRuntime(
                context,
                Data ?? new PlayAnimationModuleData());
        }
    }

    public sealed class PlayAnimationModuleRuntime : ModuleRuntime
    {
        private readonly AnimationData _animationData;
        private Animator _animator;
        private bool _originalApplyRootMotion;
        private float _originalMotionSpeed;
        private bool _settingsCaptured;

        public PlayAnimationModuleRuntime(AbilityContext context, PlayAnimationModuleData moduleData)
            : base(context, moduleData)
        {
            _animationData = moduleData != null
                ? moduleData.animationData
                : new AnimationData
                {
                    TransitionTime = 0.1f,
                    MotionSpeed = 1f,
                    Layer = 0
                };

            _animator = context != null ? context.Animator : null;
        }

        protected override void Execute()
        {
            if (Context?.Caster == null || string.IsNullOrEmpty(_animationData.AnimationName))
                return;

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
            try
            {
                base.Exit();
            }
            finally
            {
                RestoreAnimatorSettings();
            }
        }

        protected override void OnAbortEnter()
        {
            try
            {
                base.OnAbortEnter();
            }
            finally
            {
                RestoreAnimatorSettings();
            }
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

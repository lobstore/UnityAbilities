using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class AbilityTargetingFactory : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityStateData data = new AbilityStateData
        {
            ExitType = AbilityStateData.AbilityStateStrategyExitType.OnTime,
            Duration = 0f
        };

        [SerializeReference]
        private AbilityTargetingStrategyDefinition targetingStrategy = new NoTargetingStrategyDefinition();

        public AbilityTargetingStrategyDefinition TargetingStrategy => targetingStrategy;

        public override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            AbilityStateData stateData = data ?? new AbilityStateData
            {
                ExitType = AbilityStateData.AbilityStateStrategyExitType.OnTime,
                Duration = 0f
            };

            AbilityTargetingStrategyDefinition definition =
                targetingStrategy ?? new NoTargetingStrategyDefinition();

            return new AbilityTargetingRuntime(
                stateData,
                context,
                definition.Create(context));
        }
    }

    public sealed class AbilityTargetingRuntime : AbilityStateStrategyRuntime
    {
        private readonly AbilityTargetingStrategyRuntime _targetingStrategy;

        public AbilityTargetingRuntime(
            AbilityStateData data,
            AbilityContext context,
            AbilityTargetingStrategyRuntime targetingStrategy)
            : base(data, context)
        {
            _targetingStrategy = targetingStrategy;
        }

        public override void Enter()
        {
            // Resolve/clear targets before OnStrategyEnter modules execute.
            _targetingStrategy?.Enter();
            base.Enter();
        }

        public override void Update()
        {
            _targetingStrategy?.Update();
            base.Update();
        }

        public override void Exit()
        {
            try
            {
                if (_targetingStrategy != null && _targetingStrategy.RequiresResolution)
                    Context.TargetingInputProvider?.ConsumeConfirmation();

                _targetingStrategy?.Exit();
            }
            finally
            {
                try
                {
                    base.Exit();
                }
                finally
                {
                    // Input is required only while targeting. Do not retain player
                    // or AI input components through long-lived spawned objects.
                    Context.SetTargetingInputProvider(null);
                }
            }
        }

        protected override bool CanExit()
        {
            // No-targeting deliberately uses the phase's normal exit condition.
            // Set its duration to zero for an immediate transition.
            if (_targetingStrategy == null || !_targetingStrategy.RequiresResolution)
                return base.CanExit();

            // Interactive and externally supplied strategies wait for a valid
            // result; the phase timer is not an implicit confirmation.
            return _targetingStrategy.IsComplete;
        }

        protected override void TransitionRules()
        {
            // Keep the existing fixed phase flow: Targeting -> Casting.
            TransitionTo(Context.AbilityDefinition.Casting);
        }
    }
}

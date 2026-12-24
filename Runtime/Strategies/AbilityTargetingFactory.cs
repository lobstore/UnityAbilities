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

            AbilityTargetingStrategyRuntime strategyRuntime = definition.Create(context);
            if (strategyRuntime == null)
            {
                throw new InvalidOperationException(
                    "Targeting strategy definition " + definition.GetType().Name + " returned null.");
            }

            return new AbilityTargetingRuntime(
                stateData,
                context,
                strategyRuntime);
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
            _targetingStrategy = targetingStrategy ??
                throw new ArgumentNullException(nameof(targetingStrategy));
        }

        public bool AcceptsExternalTargetingData =>
            _targetingStrategy is ExternalTargetingStrategyRuntime;

        public override void Enter()
        {
            Context.TargetingSession.Begin();
            try
            {
                // A confirmation-driven strategy must resolve a fresh result
                // for this targeting phase, never reuse data from an earlier call.
                if (_targetingStrategy.RequiresConfirmation)
                    Context.SetTargetingData(null);

                _targetingStrategy.Enter();
                base.Enter();
            }
            catch
            {
                try
                {
                    _targetingStrategy.Exit();
                }
                catch (Exception cleanupException)
                {
                    Debug.LogException(cleanupException, Context.Caster);
                }
                finally
                {
                    Context.TargetingSession.End();
                }

                throw;
            }
        }

        public override void Update()
        {
            _targetingStrategy.Update();

            if (_targetingStrategy.RequiresConfirmation &&
                !_targetingStrategy.IsComplete &&
                Context.TargetingSession.TryConsumeConfirmation())
            {
                if (!_targetingStrategy.TryResolveResult(
                    Context.TargetingSession,
                    out AbilityTargetingResult targetingResult,
                    out string error) || targetingResult == null)
                {
                    Context.TargetingSession.ReportError(error);
                }
                else
                {
                    Context.SetTargetingResult(targetingResult);
                    Context.TargetingSession.ClearError();
                }
            }

            base.Update();
        }

        public override void Exit()
        {
            try
            {
                _targetingStrategy.Exit();
            }
            finally
            {
                try
                {
                    base.Exit();
                }
                finally
                {
                    Context.TargetingSession.End();
                }
            }
        }

        protected override bool CanExit()
        {
            // Non-interactive targeting follows the phase's configured exit rule.
            if (!_targetingStrategy.RequiresResolution)
                return base.CanExit();

            // Interactive, self, and externally supplied strategies leave only
            // after producing TargetingData. Confirmation alone never advances.
            return _targetingStrategy.IsComplete;
        }

        protected override void TransitionRules()
        {
            // Keep the existing fixed phase flow: Targeting -> Casting.
            TransitionTo(Context.AbilityDefinition.Casting);
        }
    }
}

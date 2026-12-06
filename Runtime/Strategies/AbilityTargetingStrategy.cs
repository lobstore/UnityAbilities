using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Configuration shared by targeting strategies for phase modules and state flags.
    /// Exit conditions are intentionally not part of this data: the selected strategy owns them.
    /// </summary>
    [Serializable]
    public sealed class AbilityTargetingPhaseData
    {
        public bool CanBeCanceled;
        public bool CanBeInterrupted;
        public bool BlockMovement;

        [SerializeReference]
        public List<ModuleDefinition> Modules = new List<ModuleDefinition>();
    }

    /// <summary>
    /// A complete targeting behaviour selected on AbilityDefinition.
    /// A strategy owns its data creation, per-frame update, and phase exit condition.
    /// </summary>
    [Serializable]
    public abstract class AbilityTargetingStrategy : AbilityStateStrategyFactory
    {
        [SerializeField] private AbilityTargetingPhaseData phase = new AbilityTargetingPhaseData();

        public sealed override AbilityStateStrategyRuntime Create(AbilityContext context)
        {
            return new AbilityTargetingRuntime(this, context);
        }

        /// <summary>Create a fresh targeting data instance for this ability execution.</summary>
        public abstract AbilityTargetingData CreateTargetingData(AbilityContext context);

        /// <summary>Update targeting data. Called once per frame while the targeting phase is active.</summary>
        public abstract void UpdateTargetingData(
            AbilityContext context,
            AbilityTargetingData data,
            float deltaTime);

        /// <summary>Return true when this strategy considers the targeting phase complete.</summary>
        public abstract bool ShouldExitPhase(AbilityContext context, AbilityTargetingData data);

        /// <summary>
        /// Creates standard data while preserving aim and candidate inputs supplied before the phase starts.
        /// Custom strategies may construct their own data type instead.
        /// </summary>
        protected AbilityTargetingData CreateDefaultTargetingData(AbilityContext context)
        {
            AbilityTargetingData data = new AbilityTargetingData(context != null ? context.Caster : null);
            AbilityTargetingData input = context != null ? context.TargetingData : null;

            if (input != null)
            {
                data.SetAim(input.Position, input.Direction);
                data.SetCandidateTargets(input.CandidateTargets);
            }

            return data;
        }

        internal AbilityStateData CreateStateData()
        {
            AbilityTargetingPhaseData source = phase ?? new AbilityTargetingPhaseData();
            return new AbilityStateData
            {
                ExitType = AbilityStateData.AbilityStateStrategyExitType.Custom,
                CanBeCanceled = source.CanBeCanceled,
                CanBeInterrupted = source.CanBeInterrupted,
                BlockMovement = source.BlockMovement,
                Modules = source.Modules ?? new List<ModuleDefinition>()
            };
        }
    }

    /// <summary>
    /// Executes the selected strategy inside the existing ability state machine.
    /// This runtime only invokes the strategy lifecycle; it contains no targeting rules.
    /// </summary>
    public sealed class AbilityTargetingRuntime : AbilityStateStrategyRuntime
    {
        private readonly AbilityTargetingStrategy _strategy;

        public AbilityTargetingRuntime(AbilityTargetingStrategy strategy, AbilityContext context)
            : base(strategy != null ? strategy.CreateStateData() : null, context)
        {
            _strategy = strategy;
        }

        public override void Enter()
        {
            AbilityTargetingData data = _strategy != null
                ? _strategy.CreateTargetingData(Context)
                : null;

            Context.SetTargetingData(data ?? new AbilityTargetingData(Context.Caster));
            base.Enter();
        }

        public override void Update()
        {
            if (_strategy == null)
            {
                Context.StateMachine.Fail();
                return;
            }

            _strategy.UpdateTargetingData(Context, Context.TargetingData, Time.deltaTime);
            base.Update();
        }

        protected override bool CustomExitRules()
        {
            return _strategy != null &&
                   _strategy.ShouldExitPhase(Context, Context.TargetingData);
        }

        protected override void TransitionRules()
        {
            TransitionTo(Context.AbilityDefinition.Casting);
        }
    }
}

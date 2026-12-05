using System;

namespace LOGIYGames.Abilities
{
    public enum TargetingConfirmationMode
    {
        Auto,
        Manual
    }

    public enum AbilityTargetSearchOrigin
    {
        Caster,
        Origin
    }

    public enum AbilityTargetSelectionMode
    {
        Radius,
        ClickSingle,
        ClickMultiple
    }

    public enum AbilityTargetingStatus
    {
        Pending,
        Completed,
        Canceled
    }

    [Serializable]
    public abstract class AbilityTargetingStrategyDefinition
    {
        public abstract AbilityTargetingStrategyRuntime Create(AbilityContext context);
    }

    /// <summary>
    /// Runtime logic which resolves the target data for an ability.
    /// It is independent from the ability state lifecycle and input device.
    /// </summary>
    public abstract class AbilityTargetingStrategyRuntime
    {
        protected AbilityContext Context { get; }

        protected AbilityTargetingStrategyRuntime(AbilityContext context)
        {
            Context = context;
        }

        public virtual void Enter() { }

        /// <summary>
        /// Returns Pending until the strategy has produced and accepted valid targeting data.
        /// </summary>
        public abstract AbilityTargetingStatus Update();

        public virtual void Exit() { }
    }
}

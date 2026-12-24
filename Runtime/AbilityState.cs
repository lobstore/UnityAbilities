using System;

namespace LOGIYGames.Abilities
{
    public sealed class AbilityState : IDisposable
    {
        public AbilityStateStrategyRuntime Strategy { get; }

        public AbilityState(AbilityStateStrategyRuntime strategy)
        {
            Strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public bool CanBeCanceled => Strategy.CanBeCanceled;
        public bool CanBeInterrupted => Strategy.CanBeInterrupted;
        public bool BlockMovement => Strategy.BlockMovement();

        public void Enter() => Strategy.Enter();
        public void Exit() => Dispose();
        public void Update() => Strategy.Update();
        public void OnAnimationEvent(string eventName) => Strategy.OnAnimationEvent(eventName);
        public void Dispose() => Strategy.Dispose();
    }
}
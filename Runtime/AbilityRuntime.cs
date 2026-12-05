using LOGIYGames.Timers;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Runtime instance of an AbilityDefinition. The owner must call Update()
    /// from its own Update loop and forward animation events when required.
    /// </summary>
    public sealed class AbilityRuntime
    {
        public AbilityData Data { get; }
        public CountdownTimer CooldownTimer { get; }
        public bool IsEnabled { get; private set; } = true;
        public bool IsRunning => StateMachine.IsRunning;
        public bool IsOnCooldown => CooldownTimer.IsRunning;

        private readonly AbilityContext _context;
        public AbilityContext Context => _context;

        public AbilityStateMachine _stateMachine;
        public AbilityStateMachine StateMachine => _stateMachine;

        public AbilityRuntime(AbilityDefinition definition, GameObject owner)
            : this(definition, owner, null)
        {
        }

        public AbilityRuntime(
            AbilityDefinition definition,
            GameObject owner,
            IAbilityInputProvider inputProvider)
        {
            _stateMachine = new AbilityStateMachine();
            _context = new AbilityContext(definition, owner, _stateMachine, null, inputProvider);
            Data = _context.AbilityDefinition.AbilityData;

            CooldownTimer = new CountdownTimer(Mathf.Max(0f, Data.Cooldown));
            StateMachine.Ended += reason =>
            {
                switch (reason)
                {
                    case AbilityEndReason.Completed:
                    case AbilityEndReason.Interrupted:
                        StartCooldown();
                        break;
                }
            };
        }

        public bool TryStart(out string failMessage)
        {
            failMessage = null;

            if (!IsEnabled)
            {
                failMessage = "Ability is not enabled.";
                return false;
            }
            if (IsRunning)
            {
                failMessage = "Ability is already running.";
                return false;
            }
            if (IsOnCooldown)
            {
                failMessage = "Ability is on cooldown.";
                return false;
            }

            AbilityStateStrategyDefinition warmupDefinition = _context.AbilityDefinition.Warmup;
            if (warmupDefinition == null)
            {
                failMessage = "Warmup definition is null.";
                return false;
            }

            AbilityStateStrategyRuntime warmup = warmupDefinition.Create(_context);
            if (warmup == null)
            {
                failMessage = "Failed to create warmup strategy.";
                return false;
            }

            StateMachine.ChangeState(new AbilityState(warmup));
            return true;
        }

        public void Update() => StateMachine.Update();

        public void OnAnimationEvent(string eventName) =>
            StateMachine.OnAnimationEvent(eventName);

        public void SetEnabled(bool isEnabled) => IsEnabled = isEnabled;

        public void SetInputProvider(IAbilityInputProvider inputProvider) =>
            _context.SetInputProvider(inputProvider);

        public void StartCooldown() => CooldownTimer.Start();

        public void StopCooldown() => CooldownTimer.Stop();

        public bool TryCancel() => StateMachine.TryCancel();
    }
}

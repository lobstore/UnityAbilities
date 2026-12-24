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
        public bool IsRunning => _stateMachine.IsRunning;
        public bool IsOnCooldown => CooldownTimer != null && CooldownTimer.IsRunning;
        public bool IsTargeting => _stateMachine?.CurrentState?.Strategy is AbilityTargetingRuntime;
        private readonly AbilityContext _context;
        private AbilityStateMachine _stateMachine;
        public AbilityStateMachine StateMachine => _stateMachine;

        public AbilityRuntime(AbilityDefinition definition, GameObject owner)
        {
            _stateMachine = new AbilityStateMachine();
            var animator = owner.GetComponent<Animator>();
            if (animator == null)
                animator = owner.GetComponentInChildren<Animator>();
            if (animator == null)
                animator = owner.GetComponentInParent<Animator>();
            _context = new AbilityContext(definition, owner, _stateMachine, animator);
            Data = _context.AbilityDefinition.AbilityData;
            if (Data.Cooldown > 0)
                CooldownTimer = new CountdownTimer(Mathf.Max(0f, Data.Cooldown));
            _stateMachine.Ended += (reason) =>
            {
                switch (reason)
                {
                    case AbilityEndReason.Completed:
                        if (CooldownTimer != null)
                            StartCooldown();
                        break;
                    case AbilityEndReason.Canceled:
                        break;
                    case AbilityEndReason.Interrupted:
                        if (CooldownTimer != null)
                            StartCooldown();
                        break;
                    case AbilityEndReason.Failed:
                        break;
                    default:
                        break;
                }

            };
            if (Data.IsPassive)
            {
                if (!TryStart(out string message))
                {
                    Debug.Log(message);
                }

            }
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

            AbilityStateStrategyFactory warmupDefinition = _context.AbilityDefinition.Warmup;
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

            _stateMachine.ChangeState(new AbilityState(warmup));
            return true;
        }

        /// <summary>Advance the active abilityDefinition state. Call once per frame.</summary>
        public void Update()
        {
            _stateMachine.Update();
        }

        /// <summary>Forward an animation event from the caster's Animator.</summary>
        public void OnAnimationEvent(string eventName)
        {
            _stateMachine.OnAnimationEvent(eventName);
        }

        public void SetEnabled(bool isEnabled)
        {
            IsEnabled = isEnabled;
        }

        public void StartCooldown()
        {
            CooldownTimer.Start();
        }

        public void StopCooldown()
        {
            CooldownTimer.Stop();
        }

        public bool TryCancel()
        {
            return _stateMachine.TryCancel();
        }

    }
}

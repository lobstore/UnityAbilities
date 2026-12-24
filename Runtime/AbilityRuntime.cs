using System;
using LOGIYGames.Timers;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Reusable runtime handle for an AbilityDefinition.
    /// Every successful activation gets a fresh state machine and context.
    /// Call Update once per frame and forward Animator events when required.
    /// </summary>
    public sealed class AbilityRuntime
    {
        private readonly AbilityDefinition _definition;
        private readonly GameObject _owner;
        private readonly Animator _animator;
        private AbilityContext _context;
        private AbilityStateMachine _stateMachine = new AbilityStateMachine();
        private AbilityTargetingData _pendingTargetingData;

        public AbilityData Data { get; }
        public CountdownTimer CooldownTimer { get; }
        public bool IsEnabled { get; private set; } = true;
        public bool IsRunning => _stateMachine != null && _stateMachine.IsRunning;
        public bool IsOnCooldown => CooldownTimer != null && CooldownTimer.IsRunning;
        public bool IsTargeting => _stateMachine?.CurrentState?.Strategy is AbilityTargetingRuntime;
        public string TargetingError => IsTargeting ? _context?.TargetingSession.LastError : null;
        public AbilityStateMachine StateMachine => _stateMachine;

        public AbilityRuntime(AbilityDefinition definition, GameObject owner)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));
            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            _definition = definition;
            _owner = owner;

            _animator = owner.GetComponent<Animator>();
            if (_animator == null)
                _animator = owner.GetComponentInChildren<Animator>();
            if (_animator == null)
                _animator = owner.GetComponentInParent<Animator>();

            Data = _definition.AbilityData;
            if (Data.Cooldown > 0f)
                CooldownTimer = new CountdownTimer(Mathf.Max(0f, Data.Cooldown));

            if (Data.IsPassive && !TryStart(out string message))
                Debug.LogWarning("Could not start passive ability: " + message, owner);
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

            AbilityWarmupFactory warmupDefinition = _definition.Warmup;
            if (warmupDefinition == null)
            {
                failMessage = "Warmup definition is null.";
                return false;
            }

            // Context and StateMachine belong to one activation. Any spawned
            // AbilityObject keeps this context after another activation starts.
            _stateMachine = new AbilityStateMachine();
            _context = new AbilityContext(
                _definition,
                _owner,
                _stateMachine,
                _animator,
                _pendingTargetingData);

            _stateMachine.Ended += HandleExecutionEnded;

            AbilityStateStrategyRuntime warmup;
            try
            {
                warmup = warmupDefinition.Create(_context);
            }
            catch (Exception exception)
            {
                failMessage = "Failed to create warmup strategy: " + exception.Message;
                _stateMachine.Ended -= HandleExecutionEnded;
                Debug.LogException(exception, _owner);
                return false;
            }

            if (warmup == null)
            {
                failMessage = "Failed to create warmup strategy.";
                _stateMachine.Ended -= HandleExecutionEnded;
                return false;
            }

            try
            {
                _stateMachine.ChangeState(new AbilityState(warmup));
                _pendingTargetingData = null;
                return true;
            }
            catch (Exception exception)
            {
                failMessage = "Failed to enter warmup state: " + exception.Message;
                Debug.LogException(exception, _owner);
                return false;
            }
        }

        private void HandleExecutionEnded(AbilityEndReason reason)
        {
            // The context may outlive this activation through spawned objects.
            // Detach the callback so those objects do not retain this runtime.
            if (_stateMachine != null)
                _stateMachine.Ended -= HandleExecutionEnded;

            switch (reason)
            {
                case AbilityEndReason.Completed:
                case AbilityEndReason.Interrupted:
                    StartCooldown();
                    break;

                case AbilityEndReason.Canceled:
                case AbilityEndReason.Failed:
                default:
                    break;
            }
        }

        /// <summary>Advance the active ability execution. Call once per frame.</summary>
        public void Update()
        {
            try
            {
                _stateMachine?.Update();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, _owner);
                try { _stateMachine?.Fail(); }
                catch (Exception cleanupException) { Debug.LogException(cleanupException, _owner); }
            }
        }

        /// <summary>Forward an animation event from the caster's Animator.</summary>
        public void OnAnimationEvent(string eventName)
        {
            try
            {
                _stateMachine?.OnAnimationEvent(eventName);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, _owner);
                try { _stateMachine?.Fail(); }
                catch (Exception cleanupException) { Debug.LogException(cleanupException, _owner); }
            }
        }

        /// <summary>
        /// Supplies resolved targeting data before activation, or while an
        /// ExternalTargetingStrategy is active. Other strategies own their result.
        /// </summary>
        public void SetTargetingData(AbilityTargetingData targetingData)
        {
            TrySetTargetingData(targetingData);
        }

        /// <summary>
        /// Attempts to supply externally resolved targeting data.
        /// Returns false when an execution is active outside ExternalTargeting.
        /// </summary>
        public bool TrySetTargetingData(AbilityTargetingData targetingData)
        {
            if (!IsRunning)
            {
                _pendingTargetingData = targetingData != null ? targetingData.Copy() : null;
                return true;
            }

            AbilityTargetingRuntime targetingRuntime =
                _stateMachine?.CurrentState?.Strategy as AbilityTargetingRuntime;

            if (_context == null ||
                targetingRuntime == null ||
                !targetingRuntime.AcceptsExternalTargetingData)
            {
                return false;
            }

            _context.SetTargetingData(targetingData);
            return true;
        }

        /// <summary>Supplies the current world-space aim ray while the Targeting phase is active.</summary>
        public bool TrySetTargetingAimRay(Ray ray)
        {
            return IsTargeting && _context != null && _context.TargetingSession.SetAimRay(ray);
        }

        /// <summary>Supplies or clears the selected GameObject while the Targeting phase is active.</summary>
        public bool TrySetTargetingTarget(GameObject target)
        {
            return IsTargeting && _context != null && _context.TargetingSession.SetSelectedTarget(target);
        }

        /// <summary>Confirms the current aim ray or selected target.</summary>
        public bool ConfirmTargeting()
        {
            return IsTargeting && _context != null && _context.TargetingSession.Confirm();
        }

        /// <summary>Cancels the active ability from its Targeting phase, if that phase is cancelable.</summary>
        public bool TryCancelTargeting()
        {
            return IsTargeting && TryCancel();
        }

        public void SetEnabled(bool isEnabled)
        {
            IsEnabled = isEnabled;
        }

        public void StartCooldown()
        {
            CooldownTimer?.Start();
        }

        public void StopCooldown()
        {
            CooldownTimer?.Stop();
        }

        public bool TryCancel()
        {
            if (_stateMachine == null)
                return false;

            try
            {
                return _stateMachine.TryCancel();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, _owner);
                return false;
            }
        }
    }
}

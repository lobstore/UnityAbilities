using System;
using LOGIYGames.Timers;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Runtime instance of an ability definition. The owner advances it once per frame
    /// and forwards animation events from the relevant Animator.
    /// </summary>
    public sealed class AbilityRuntime : IDisposable
    {
        public AbilityData Data { get; }
        public CountdownTimer CooldownTimer { get; }
        public bool IsEnabled { get; private set; } = true;
        public bool IsRunning => !_isDisposed && _stateMachine.IsRunning;
        public bool IsOnCooldown => !_isDisposed && CooldownTimer != null && CooldownTimer.IsRunning;
        public bool IsTargeting => !_isDisposed && _stateMachine.CurrentState?.Strategy is AbilityTargetingRuntime;
        public AbilityStateMachine StateMachine => _stateMachine;

        private readonly AbilityContext _context;
        private readonly AbilityStateMachine _stateMachine;
        private bool _isDisposed;

        public AbilityRuntime(AbilityDefinition definition, GameObject owner)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));
            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            _stateMachine = new AbilityStateMachine();

            Animator animator = owner.GetComponent<Animator>();
            if (animator == null)
                animator = owner.GetComponentInChildren<Animator>();
            if (animator == null)
                animator = owner.GetComponentInParent<Animator>();

            _context = new AbilityContext(definition, owner, _stateMachine, animator);
            Data = definition.AbilityData;

            float cooldown = Data.Cooldown;
            if (float.IsNaN(cooldown) || float.IsInfinity(cooldown) || cooldown < 0f)
                cooldown = 0f;

            CooldownTimer = new CountdownTimer(cooldown);
            _stateMachine.Ended += HandleAbilityEnded;

            if (Data.IsPassive && !TryStart(out string failMessage))
                Debug.LogError($"Could not start passive ability '{Data.Name}': {failMessage}", owner);
        }

        public bool TryStart(out string failMessage)
        {
            failMessage = null;

            if (_isDisposed)
                return Fail("Ability runtime has been disposed.", out failMessage);
            if (!IsEnabled)
                return Fail("Ability is disabled.", out failMessage);
            if (IsRunning)
                return Fail("Ability is already running.", out failMessage);
            if (IsOnCooldown)
                return Fail("Ability is on cooldown.", out failMessage);
            if (_context.Caster == null)
                return Fail("Ability owner no longer exists.", out failMessage);
            if (!_context.AbilityDefinition.TryValidate(out failMessage))
                return false;

            AbilityState initialState = null;
            try
            {
                _context.ResetTargetingData();

                AbilityWarmupFactory warmupFactory = _context.AbilityDefinition.Warmup;
                AbilityStateStrategyRuntime warmup = warmupFactory.Create(_context);
                if (warmup == null)
                    return Fail("Warmup factory returned a null runtime.", out failMessage);

                initialState = new AbilityState(warmup);
                _stateMachine.ChangeState(initialState);
                return true;
            }
            catch (Exception exception)
            {
                try
                {
                    initialState?.Dispose();
                }
                catch (Exception cleanupException)
                {
                    Debug.LogException(cleanupException, _context.Caster);
                }

                failMessage = $"Unable to start ability: {exception.Message}";
                Debug.LogException(exception, _context.Caster);
                return false;
            }
        }

        public void Update()
        {
            if (_isDisposed)
                return;

            if (_context.Caster == null)
            {
                Dispose();
                return;
            }

            _stateMachine.Update();
        }

        public void OnAnimationEvent(string eventName)
        {
            if (!_isDisposed && !string.IsNullOrEmpty(eventName))
                _stateMachine.OnAnimationEvent(eventName);
        }

        public void SetEnabled(bool isEnabled)
        {
            if (!_isDisposed)
                IsEnabled = isEnabled;
        }

        public void StartCooldown()
        {
            if (!_isDisposed)
                CooldownTimer?.Start();
        }

        public void StopCooldown()
        {
            if (!_isDisposed)
                CooldownTimer?.Stop();
        }

        public void Cancel()
        {
            if (!_isDisposed)
                _stateMachine.Cancel();
        }

        public void Interrupt()
        {
            if (!_isDisposed)
                _stateMachine.Interrupt();
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _stateMachine.Ended -= HandleAbilityEnded;

            try
            {
                _stateMachine.Dispose();
            }
            finally
            {
                CooldownTimer?.Stop();
            }
        }

        private void HandleAbilityEnded(AbilityEndReason reason)
        {
            if (!_isDisposed &&
                (reason == AbilityEndReason.Completed || reason == AbilityEndReason.Interrupted))
            {
                StartCooldown();
            }
        }

        private static bool Fail(string message, out string failMessage)
        {
            failMessage = message;
            return false;
        }
    }
}
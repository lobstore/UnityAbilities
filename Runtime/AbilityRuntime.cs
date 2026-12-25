using LOGIYGames.Timers;
using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public sealed class AbilityRuntime
    {
        private readonly AbilityContext _context;
        private readonly AbilityStateMachine _stateMachine;

        public AbilityData Data { get; }
        public CountdownTimer CooldownTimer { get; }
        public AbilityStateMachine StateMachine => _stateMachine;

        public bool IsEnabled { get; private set; } = true;
        public bool IsRunning => _stateMachine.IsRunning;
        public bool IsOnCooldown => CooldownTimer.IsRunning;
        public bool IsTargeting => _stateMachine.CurrentState?.Strategy is AbilityTargetingRuntime;

        public AbilityRuntime(AbilityDefinition definition, GameObject owner)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));
            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            _stateMachine = new AbilityStateMachine();
            var animator = owner.GetComponent<Animator>()
                ?? owner.GetComponentInChildren<Animator>()
                ?? owner.GetComponentInParent<Animator>();

            _context = new AbilityContext(definition, owner, _stateMachine, animator);
            Data = definition.AbilityData;
            CooldownTimer = new CountdownTimer(Mathf.Max(0f, Data.Cooldown));

            _stateMachine.Ended += HandleStateEnded;

            if (Data.IsPassive && !TryStart(out var error))
                Debug.LogWarning($"Could not start passive ability '{Data.Name}': {error}", owner);
        }

        public bool TryStart(out string failMessage)
        {
            failMessage = null;

            if (!IsEnabled)
                failMessage = "Ability is disabled.";
            else if (IsRunning)
                failMessage = "Ability is already running.";
            else if (IsOnCooldown)
                failMessage = "Ability is on cooldown.";
            else if (_context.AbilityDefinition.Warmup == null)
                failMessage = "Warmup definition is missing.";

            if (failMessage != null)
                return false;

            var warmup = _context.AbilityDefinition.Warmup.Create(_context);
            if (warmup == null)
            {
                failMessage = "Warmup strategy could not be created.";
                return false;
            }

            _stateMachine.ChangeState(new AbilityState(warmup));
            return true;
        }

        public void Update()
        {
            _stateMachine.Update();
        }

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

        public void Cancel()
        {
            _stateMachine.Cancel();
        }

        private void HandleStateEnded(AbilityEndReason reason)
        {
            if (reason == AbilityEndReason.Completed || reason == AbilityEndReason.Interrupted)
                StartCooldown();
        }
    }
}
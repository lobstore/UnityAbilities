using System;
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
        private readonly AbilityContext _context;

        public AbilityData Data { get; }
        public AbilityContext Context => _context;
        public AbilityStateMachine StateMachine { get; }
        public CountdownTimer CooldownTimer { get; }
        public bool IsEnabled { get; private set; }
        public bool IsRunning => StateMachine.IsRunning;
        public bool IsOnCooldown => CooldownTimer.IsRunning;

        public AbilityRuntime(AbilityContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));
            if (context.AbilityDefinition == null)
                throw new ArgumentException("AbilityContext must contain an AbilityDefinition.", nameof(context));

            _context = context;
            Data = context.AbilityDefinition.AbilityData;

            // Use an already supplied state machine when one exists, but always
            // write it back to the context so every strategy sees the same instance.
            StateMachine = context.StateMachine ?? new AbilityStateMachine();
            context.StateMachine = StateMachine;

            CooldownTimer = new CountdownTimer(Mathf.Max(0f, Data.Cooldown));
            StateMachine.Finished += StartCooldown;
        }

        public AbilityRuntime(AbilityDefinition definition, GameObject caster)
            : this(new AbilityContext(definition, caster))
        {
        }

        public bool TryStart()
        {
            if (!IsEnabled || IsRunning || IsOnCooldown)
                return false;

            AbilityStateStrategyDefinition warmupDefinition = _context.AbilityDefinition.Warmup;
            if (warmupDefinition == null)
                return false;

            AbilityStateStrategyRuntime warmup = warmupDefinition.Create(_context);
            if (warmup == null)
                return false;

            StateMachine.ChangeState(new AbilityState(warmup));
            return true;
        }

        /// <summary>Advance the active ability state. Call once per frame.</summary>
        public void Update()
        {
            StateMachine.Update();
        }

        /// <summary>Forward an animation event from the caster's Animator.</summary>
        public void OnAnimationEvent(string eventName)
        {
            StateMachine.OnAnimationEvent(eventName);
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
            return StateMachine.TryCancel();
        }

    }
}

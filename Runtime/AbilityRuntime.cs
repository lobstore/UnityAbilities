using LOGIYGames.Timers;
using System;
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
        {
            _stateMachine = new AbilityStateMachine();
            _context = new AbilityContext(definition, owner, _stateMachine);
            Data = _context.AbilityDefinition.AbilityData;

            CooldownTimer = new CountdownTimer(Mathf.Max(0f, Data.Cooldown));
            StateMachine.Ended += (reason) =>
            {
                switch (reason)
                {
                    case AbilityEndReason.Completed:
                        StartCooldown();
                        break;
                    case AbilityEndReason.Canceled:
                        break;
                    case AbilityEndReason.Interrupted:
                        StartCooldown();
                        break;
                    case AbilityEndReason.Failed:
                        break;
                    default:
                        break;
                }

            };
        }

        /// <summary>
        /// Start the ability using targeting data previously assigned to the context.
        /// </summary>
        public bool TryStart(out string failMessage)
        {
            return TryStartInternal(default, false, out failMessage);
        }

        /// <summary>
        /// Start the ability using values resolved by the input provider for this activation.
        /// No camera lookup is performed by the ability runtime or targeting strategies.
        /// </summary>
        public bool TryStart(AbilityTargetingInputData targetingInputData, out string failMessage)
        {
            return TryStartInternal(targetingInputData, true, out failMessage);
        }

        private bool TryStartInternal(
            AbilityTargetingInputData targetingInputData,
            bool hasTargetingInputData,
            out string failMessage)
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

            if (hasTargetingInputData)
            {
                _context.SetTargetingInputData(targetingInputData);
                _context.SetTargetingData(new AbilityTargetingData());
            }
            else
            {
                _context.ClearTargetingInputData();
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

        /// <summary>Advance the active abilityDefinition state. Call once per frame.</summary>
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

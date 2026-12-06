using LOGIYGames.Timers;
using System.Collections.Generic;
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
        public bool IsOnCooldown => CooldownTimer.IsRunning;
        public AbilityTargetingData TargetingData => _context.TargetingData;

        private readonly AbilityContext _context;
        private readonly List<GameObject> _candidateTargets = new List<GameObject>();
        private bool _hasAimOverride;
        private Vector3 _aimPosition;
        private Vector3 _aimDirection;

        public AbilityStateMachine _stateMachine;

        public AbilityRuntime(AbilityDefinition definition, GameObject owner)
        {
            _stateMachine = new AbilityStateMachine();
            _context = new AbilityContext(definition, owner, _stateMachine, new AbilityTargetingData(owner));
            Data = _context.AbilityDefinition.AbilityData;

            CooldownTimer = new CountdownTimer(Mathf.Max(0f, Data.Cooldown));
            _stateMachine.Ended += (reason) =>
            {
                switch (reason)
                {
                    case AbilityEndReason.Completed:
                    case AbilityEndReason.Interrupted:
                        StartCooldown();
                        break;
                    case AbilityEndReason.Canceled:
                    case AbilityEndReason.Failed:
                        break;
                    default:
                        break;
                }
            };
        }

        /// <summary>Optional input for targeting strategies that use a world-space aim point.</summary>
        public void SetAim(Vector3 position, Vector3 direction)
        {
            _hasAimOverride = true;
            _aimPosition = position;
            _aimDirection = direction;
            _context.TargetingData.SetAim(position, direction);
        }

        /// <summary>Optional input for strategies that consume an externally built candidate list.</summary>
        public void SetCandidateTargets(IEnumerable<GameObject> targets)
        {
            _candidateTargets.Clear();
            if (targets != null)
            {
                foreach (GameObject target in targets)
                {
                    if (target != null && !_candidateTargets.Contains(target))
                        _candidateTargets.Add(target);
                }
            }

            _context.TargetingData.SetCandidateTargets(_candidateTargets);
        }

        /// <summary>Confirms the currently active targeting data. The selected strategy decides whether this exits its phase.</summary>
        public void ConfirmTargeting()
        {
            _context.TargetingData?.Confirm();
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

            ResetTargetingInputs();

            AbilityStateStrategyRuntime warmup = warmupDefinition.Create(_context);
            if (warmup == null)
            {
                failMessage = "Failed to create warmup strategy.";
                return false;
            }

            _stateMachine.ChangeState(new AbilityState(warmup));
            return true;
        }

        private void ResetTargetingInputs()
        {
            AbilityTargetingData input = new AbilityTargetingData(_context.Caster);
            if (_hasAimOverride)
                input.SetAim(_aimPosition, _aimDirection);

            input.SetCandidateTargets(_candidateTargets);
            _context.SetTargetingData(input);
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

        public bool TryCancel()
        {
            return _stateMachine.TryCancel();
        }
    }
}

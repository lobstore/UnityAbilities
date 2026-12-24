using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Input mailbox for one active Targeting phase.
    /// Input is submitted by a player controller or AI and consumed by the
    /// configured targeting strategy on the ability's next Update.
    /// </summary>
    public sealed class AbilityTargetingSession
    {
        private bool _isActive;
        private bool _hasAimRay;
        private bool _confirmationRequested;
        private Ray _aimRay;
        private GameObject _selectedTarget;

        public bool IsActive => _isActive;
        public string LastError { get; private set; }

        internal void Begin()
        {
            _isActive = true;
            _hasAimRay = false;
            _confirmationRequested = false;
            _aimRay = default(Ray);
            _selectedTarget = null;
            LastError = null;
        }

        internal void End()
        {
            _isActive = false;
            _hasAimRay = false;
            _confirmationRequested = false;
            _aimRay = default(Ray);
            _selectedTarget = null;
            LastError = null;
        }

        /// <summary>Updates the world-space ray used by raycast and plane strategies.</summary>
        public bool SetAimRay(Ray ray)
        {
            if (!_isActive)
                return false;

            float directionLengthSquared = ray.direction.sqrMagnitude;
            if (!IsFinite(ray.origin.x) ||
                !IsFinite(ray.origin.y) ||
                !IsFinite(ray.origin.z) ||
                float.IsNaN(directionLengthSquared) ||
                float.IsInfinity(directionLengthSquared) ||
                directionLengthSquared <= 0.000001f)
            {
                _hasAimRay = false;
                ReportError("The targeting aim ray has a zero or invalid direction.");
                return false;
            }

            _aimRay = new Ray(ray.origin, ray.direction / Mathf.Sqrt(directionLengthSquared));
            _hasAimRay = true;
            return true;
        }

        /// <summary>Updates or clears the currently selected GameObject.</summary>
        public bool SetSelectedTarget(GameObject target)
        {
            if (!_isActive)
                return false;

            _selectedTarget = target;
            return true;
        }

        /// <summary>
        /// Queues a one-shot confirmation. The strategy consumes it once during
        /// the next AbilityRuntime.Update call.
        /// </summary>
        public bool Confirm()
        {
            if (!_isActive)
                return false;

            _confirmationRequested = true;
            LastError = null;
            return true;
        }

        internal bool TryConsumeConfirmation()
        {
            if (!_isActive || !_confirmationRequested)
                return false;

            _confirmationRequested = false;
            return true;
        }

        public bool TryGetAimRay(out Ray ray)
        {
            ray = _aimRay;
            return _isActive && _hasAimRay;
        }

        public bool TryGetSelectedTarget(out GameObject target)
        {
            target = _selectedTarget;
            return _isActive && target != null;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        internal void ReportError(string message)
        {
            LastError = string.IsNullOrEmpty(message)
                ? "The targeting strategy could not resolve the current input."
                : message;
        }

        internal void ClearError()
        {
            LastError = null;
        }
    }
}

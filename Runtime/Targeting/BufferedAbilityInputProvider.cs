using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// A camera- and Input System-independent input buffer shared by player and AI
    /// ability controllers. Controllers push world-space input into this provider.
    /// </summary>
    public sealed class BufferedAbilityInputProvider : AbilityInputProvider
    {
        private Transform _origin;

        private bool _hasTargetPosition;
        private Vector3 _targetPosition;

        private GameObject _clickedTarget;
        private bool _targetConfirmed;
        private bool _targetCanceled;

        public override Transform Origin => _origin;
        public override bool IsTargetConfirmed => _targetConfirmed;
        public override bool IsTargetCanceled => _targetCanceled;

        public BufferedAbilityInputProvider(Transform origin)
        {
            _origin = origin;
        }

        /// <summary>
        /// Updates the coordinate frame used by PositionTargeting and Origin-based
        /// entity searches. It can be a caster pivot, aim pivot, or another transform.
        /// </summary>
        public void SetOrigin(Transform origin)
        {
            _origin = origin;
        }

        /// <summary>
        /// Supplies a world-space point. The point is persistent until replaced or
        /// ClearTargetPosition is called, which allows Manual targeting to keep
        /// updating while the player moves the pointer or the AI changes its intent.
        /// </summary>
        public void SetTargetPosition(Vector3 worldPosition)
        {
            _targetPosition = worldPosition;
            _hasTargetPosition = true;
        }

        /// <summary>
        /// Supplies coordinates on the local XZ plane of Origin.
        /// x maps to Origin.right, y maps to Origin.forward.
        /// </summary>
        public bool SetTargetPlaneCoordinates(Vector2 localXZ)
        {
            if (_origin == null)
                return false;

            Vector3 localPoint = new Vector3(localXZ.x, 0f, localXZ.y);
            SetTargetPosition(_origin.TransformPoint(localPoint));
            return true;
        }

        /// <summary>
        /// Converts a world-space ray into a point on the plane through Origin.position
        /// with Origin.up as its normal. The provider receives a Ray, not a Camera,
        /// so it can be driven by a player view or by an AI-generated ray.
        /// </summary>
        public bool SetTargetPositionFromRay(Ray ray)
        {
            if (_origin == null)
            {
                ClearTargetPosition();
                return false;
            }

            Plane targetingPlane = new Plane(_origin.up, _origin.position);
            if (!targetingPlane.Raycast(ray, out float distance))
            {
                ClearTargetPosition();
                return false;
            }

            SetTargetPosition(ray.GetPoint(distance));
            return true;
        }

        public void ClearTargetPosition()
        {
            _hasTargetPosition = false;
            _targetPosition = default;
        }

        public override bool TryGetTargetPosition(out Vector3 position)
        {
            position = _targetPosition;
            return _hasTargetPosition;
        }

        /// <summary>
        /// Pushes a directly selected object. This is useful for AI and for UI systems
        /// that already know which object was clicked.
        /// </summary>
        public void SetClickedTarget(GameObject target)
        {
            _clickedTarget = AbilityTarget.Resolve(target);
        }

        /// <summary>
        /// Resolves a player pointer ray to the first collider hit. The target strategy
        /// still validates that the resolved object belongs to its current candidate set.
        /// </summary>
        public bool SetClickedTargetFromRay(
            Ray ray,
            LayerMask hitLayers,
            float maxDistance = 1000f)
        {
            _clickedTarget = null;

            if (hitLayers.value == 0 || maxDistance <= 0f)
                return false;

            if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                maxDistance,
                hitLayers,
                QueryTriggerInteraction.Ignore))
            {
                return false;
            }

            _clickedTarget = AbilityTarget.Resolve(hit.collider.gameObject);
            return _clickedTarget != null;
        }

        public override bool TryGetClickedTarget(out GameObject target)
        {
            target = _clickedTarget;
            _clickedTarget = null;
            return target != null;
        }

        /// <summary>
        /// One-frame confirmation signal. Call ResetFrameInput after AbilityRuntime.Update.
        /// </summary>
        public void ConfirmTarget()
        {
            if (!_targetCanceled)
                _targetConfirmed = true;
        }

        /// <summary>
        /// One-frame cancellation signal. Cancellation takes precedence over confirmation.
        /// </summary>
        public void CancelTarget()
        {
            _targetCanceled = true;
            _targetConfirmed = false;
        }

        /// <summary>
        /// Clears click/confirm/cancel signals after the ability runtime has processed
        /// the current frame. The last target position is intentionally preserved.
        /// </summary>
        public void ResetFrameInput()
        {
            _clickedTarget = null;
            _targetConfirmed = false;
            _targetCanceled = false;
        }
    }
}

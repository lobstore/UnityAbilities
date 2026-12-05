using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Common input contract for player-controlled and AI-controlled abilities.
    /// Confirmation and cancellation should be exposed as one-frame signals.
    /// </summary>
    public interface IAbilityInputProvider
    {
        Transform Origin { get; }

        bool TryGetTargetPosition(out Vector3 position);
        bool TryGetClickedTarget(out GameObject target);

        bool IsTargetConfirmed { get; }
        bool IsTargetCanceled { get; }

        IReadOnlyList<GameObject> FindTargets(Vector3 center, float radius, LayerMask layers);
    }

    /// <summary>
    /// Shared implementation for target queries. Player and AI providers can derive
    /// from this class and supply their own position, click, confirm and cancel input.
    /// This class deliberately has no Camera dependency.
    /// </summary>
    public abstract class AbilityInputProvider : IAbilityInputProvider
    {
        private readonly Collider[] _overlapBuffer = new Collider[64];
        private readonly List<GameObject> _targetBuffer = new List<GameObject>();
        private readonly HashSet<GameObject> _uniqueTargets = new HashSet<GameObject>();

        public abstract Transform Origin { get; }

        public abstract bool TryGetTargetPosition(out Vector3 position);
        public abstract bool TryGetClickedTarget(out GameObject target);

        public abstract bool IsTargetConfirmed { get; }

        public virtual bool IsTargetCanceled => false;

        /// <summary>
        /// Finds unique target objects within a sphere and on the supplied layers.
        /// Add AbilityTarget to a character/root object when its colliders are children.
        /// </summary>
        public virtual IReadOnlyList<GameObject> FindTargets(
            Vector3 center,
            float radius,
            LayerMask layers)
        {
            _targetBuffer.Clear();
            _uniqueTargets.Clear();

            if (radius < 0f || layers.value == 0)
                return _targetBuffer;

            int count = Physics.OverlapSphereNonAlloc(
                center,
                radius,
                _overlapBuffer,
                layers,
                QueryTriggerInteraction.Collide);

            if (count == _overlapBuffer.Length)
            {
                // Fall back to the allocating query when the reusable buffer is full,
                // so valid targets are not silently omitted in crowded encounters.
                Collider[] overlaps = Physics.OverlapSphere(
                    center,
                    radius,
                    layers,
                    QueryTriggerInteraction.Collide);

                for (int i = 0; i < overlaps.Length; i++)
                    AddTarget(overlaps[i]);
            }
            else
            {
                for (int i = 0; i < count; i++)
                    AddTarget(_overlapBuffer[i]);
            }

            return _targetBuffer;
        }

        private void AddTarget(Collider collider)
        {
            if (collider == null)
                return;

            GameObject target = AbilityTarget.Resolve(collider.gameObject);
            if (target != null && _uniqueTargets.Add(target))
                _targetBuffer.Add(target);
        }
    }
}

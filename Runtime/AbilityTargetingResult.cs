using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Immutable targeting result produced by a targeting strategy or resolver.
    /// Targets contains canonical target GameObjects, not necessarily the collider objects.
    /// </summary>
    public sealed class AbilityTargetingResult
    {
        private readonly ReadOnlyCollection<GameObject> _targets;

        public Vector3 Position { get; }
        public Vector3 Normal { get; }
        public IReadOnlyList<GameObject> Targets => _targets;
        public float Distance { get; }
        public Collider HitCollider { get; }

        public AbilityTargetingResult(
            Vector3 position,
            Vector3 normal,
            IEnumerable<GameObject> targets,
            float distance = 0f,
            Collider hitCollider = null)
        {
            Position = position;
            Normal = normal;
            Distance = Mathf.Max(0f, distance);
            HitCollider = hitCollider;

            List<GameObject> targetCopy = new List<GameObject>();
            if (targets != null)
            {
                foreach (GameObject target in targets)
                {
                    if (target != null && !targetCopy.Contains(target))
                        targetCopy.Add(target);
                }
            }

            _targets = targetCopy.AsReadOnly();
        }

        /// <summary>Creates a defensive legacy data copy for existing AbilityObject modules.</summary>
        public AbilityTargetingData ToAbilityTargetingData()
        {
            return new AbilityTargetingData
            {
                Position = Position,
                Normal = Normal,
                Targets = new List<GameObject>(_targets)
            };
        }

        public static AbilityTargetingResult FromAbilityTargetingData(AbilityTargetingData data)
        {
            if (data == null)
                return null;

            return new AbilityTargetingResult(
                data.Position,
                data.Normal,
                data.Targets);
        }
    }
}

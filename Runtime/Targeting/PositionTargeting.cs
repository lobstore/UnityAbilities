using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct PositionTargetingData
    {
        public TargetingConfirmationMode ConfirmationMode;

        [Min(0f)]
        [Tooltip("Maximum distance from the caster on the Origin plane. Zero means unlimited.")]
        public float MaxDistance;
    }

    [Serializable]
    public sealed class PositionTargetingDefinition : AbilityTargetingStrategyDefinition
    {
        [SerializeField] private PositionTargetingData data = new PositionTargetingData
        {
            ConfirmationMode = TargetingConfirmationMode.Auto
        };

        public PositionTargetingData Data => data;

        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new PositionTargetingRuntime(context, data);
        }
    }

    public sealed class PositionTargetingRuntime : AbilityTargetingStrategyRuntime
    {
        private readonly PositionTargetingData _data;

        public PositionTargetingRuntime(AbilityContext context, PositionTargetingData data)
            : base(context)
        {
            _data = data;
        }

        public override AbilityTargetingStatus Update()
        {
            IAbilityInputProvider input = Context.InputProvider;
            if (input == null || !input.TryGetTargetPosition(out Vector3 requestedPosition))
                return AbilityTargetingStatus.Pending;

            Transform origin = input.Origin;
            if (origin == null && Context.Caster != null)
                origin = Context.Caster.transform;

            if (origin == null)
                return AbilityTargetingStatus.Pending;

            Vector3 planeNormal = origin.up.sqrMagnitude > 0.000001f
                ? origin.up.normalized
                : Vector3.up;

            // Project the requested world position onto the local XZ plane of Origin.
            Vector3 position = origin.position +
                Vector3.ProjectOnPlane(requestedPosition - origin.position, planeNormal);

            Transform caster = Context.Caster != null ? Context.Caster.transform : null;
            if (_data.MaxDistance > 0f && caster != null)
            {
                Vector3 casterOnPlane = origin.position +
                    Vector3.ProjectOnPlane(caster.position - origin.position, planeNormal);

                Vector3 offset = position - casterOnPlane;
                float maxDistanceSqr = _data.MaxDistance * _data.MaxDistance;
                if (offset.sqrMagnitude > maxDistanceSqr)
                    position = casterOnPlane + offset.normalized * _data.MaxDistance;
            }

            Vector3 direction = caster != null
                ? Vector3.ProjectOnPlane(position - caster.position, planeNormal)
                : Vector3.zero;

            if (direction.sqrMagnitude <= 0.000001f && caster != null)
                direction = Vector3.ProjectOnPlane(caster.forward, planeNormal);

            if (direction.sqrMagnitude <= 0.000001f)
                direction = Vector3.ProjectOnPlane(origin.forward, planeNormal);

            if (direction.sqrMagnitude <= 0.000001f)
                direction = Vector3.forward;

            Context.SetTargetingData(new AbilityTargetingData
            {
                Position = position,
                Direction = direction.normalized,
                Targets = new List<GameObject>()
            });

            if (_data.ConfirmationMode == TargetingConfirmationMode.Auto ||
                input.IsTargetConfirmed)
            {
                return AbilityTargetingStatus.Completed;
            }

            return AbilityTargetingStatus.Pending;
        }
    }
}

using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityMoveData
    {
        [Min(0f)] public float maxSpeed;
        [Min(0f)] public float acceleration;
        [Min(0f)] public float deceleration;
    }

    public class AbilityObjectMoveModuleRuntime : AbilityObjectModuleRuntime
    {
        private readonly Rigidbody _rigidbody;
        private readonly AbilityMoveData _data;

        public AbilityObjectMoveModuleRuntime(
            AbilityContext context,
            AbilityObject abilityObject,
            AbilityMoveData data) : base(context, abilityObject)
        {
            _data = data;
            _rigidbody = abilityObject.GetComponent<Rigidbody>();
            if (_rigidbody == null)
                throw new InvalidOperationException(
                    $"'{nameof(AbilityObjectMoveModuleRuntime)}' requires a Rigidbody on '{abilityObject.name}'.");

            if (!IsFiniteNonNegative(data.maxSpeed) ||
                !IsFiniteNonNegative(data.acceleration) ||
                !IsFiniteNonNegative(data.deceleration))
            {
                throw new ArgumentOutOfRangeException(nameof(data), "Movement values must be finite and non-negative.");
            }

            _rigidbody.isKinematic = false;
        }

        public override void PhysicsUpdate(float deltaTime)
        {
            if (_rigidbody == null)
                return;

            Vector3 velocity = _rigidbody.linearVelocity;
            float speed = velocity.magnitude;
            float maximumSpeed = Mathf.Max(0f, _data.maxSpeed);

            if (speed < maximumSpeed)
            {
                Vector3 direction = AbilityObject.transform.forward;
                if (direction.sqrMagnitude > Mathf.Epsilon)
                {
                    _rigidbody.AddForce(
                        direction.normalized * _data.acceleration,
                        ForceMode.Acceleration);
                }
            }
            else if (speed > maximumSpeed)
            {
                _rigidbody.linearVelocity = Vector3.MoveTowards(
                    velocity,
                    velocity.normalized * maximumSpeed,
                    _data.deceleration * Mathf.Max(0f, deltaTime));
            }
        }

        private static bool IsFiniteNonNegative(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) && value >= 0f;
        }
    }

    [Serializable]
    public class AbilityObjectMoveModuleDefinition : AbilityObjectModuleDefinition
    {
        [SerializeField]
        private AbilityMoveData data = new AbilityMoveData
        {
            maxSpeed = 5f,
            acceleration = 10f,
            deceleration = 10f
        };

        public override string ValidationError
        {
            get
            {
                return IsFiniteNonNegative(data.maxSpeed) &&
                       IsFiniteNonNegative(data.acceleration) &&
                       IsFiniteNonNegative(data.deceleration)
                    ? null
                    : "Movement values must be finite and non-negative.";
            }
        }

        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            if (!string.IsNullOrEmpty(ValidationError))
                throw new InvalidOperationException(ValidationError);

            return new AbilityObjectMoveModuleRuntime(context, abilityObject, data);
        }

        private static bool IsFiniteNonNegative(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) && value >= 0f;
        }
    }
}
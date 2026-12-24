using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityMoveData
    {
        public float maxSpeed;
        public float acceleration;
        public float deceleration;
    }

    public class AbilityObjectMoveModuleRuntime : AbilityObjectModuleRuntime
    {
        private readonly Rigidbody _rigidbody;
        private readonly AbilityMoveData _data;

        public AbilityObjectMoveModuleRuntime(
            AbilityContext context,
            AbilityObject abilityObject,
            AbilityMoveData data)
            : base(context, abilityObject)
        {
            _data = data;

            if (abilityObject == null)
            {
                Debug.LogError("Move module requires an AbilityObject.");
                return;
            }

            _rigidbody = abilityObject.GetComponent<Rigidbody>();
            if (_rigidbody == null)
            {
                Debug.LogError("Move module requires a Rigidbody on " + abilityObject.name + ".", abilityObject);
                return;
            }

            _rigidbody.isKinematic = false;
        }

        public override void PhysicsUpdate(float deltaTime)
        {
            if (_rigidbody == null || AbilityObject == null)
                return;

            float maxSpeed = Mathf.Max(0f, _data.maxSpeed);
            float acceleration = Mathf.Max(0f, _data.acceleration);
            float deceleration = Mathf.Max(0f, _data.deceleration);

            if (_rigidbody.linearVelocity.magnitude < maxSpeed)
            {
                _rigidbody.AddForce(
                    AbilityObject.transform.forward * acceleration,
                    ForceMode.Acceleration);
            }
            else
            {
                _rigidbody.AddForce(
                    -_rigidbody.linearVelocity * deceleration,
                    ForceMode.Acceleration);
            }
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

        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            return new AbilityObjectMoveModuleRuntime(context, abilityObject, data);
        }
    }
}

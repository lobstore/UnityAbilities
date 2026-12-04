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
        Rigidbody rb;
        AbilityMoveData _data;
        public AbilityObjectMoveModuleRuntime(AbilityContext context, AbilityObject abilityObject, AbilityMoveData data) : base(context, abilityObject)
        {
            _data = data;
            rb = AbilityObject.GetComponent<Rigidbody>();
            rb.isKinematic = false;
        }
        public override void PhysicsUpdate(float deltaTime)
        {
            base.PhysicsUpdate(deltaTime);
            if (rb.linearVelocity.magnitude < _data.maxSpeed)
            {
                rb.AddForce(AbilityObject.transform.forward * _data.acceleration, ForceMode.Acceleration);

            }
            else
            {
                rb.AddForce(-rb.linearVelocity * _data.deceleration, ForceMode.Acceleration);
            }
        }
    }
    [Serializable]
    public class AbilityObjectMoveModuleDefinition : AbilityObjectModuleDefinition
    {
        [SerializeField]
        AbilityMoveData data = new()
        {
            maxSpeed = 5,
            acceleration = 10,
            deceleration = 10
        };
        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            return new AbilityObjectMoveModuleRuntime(context, abilityObject, data);
        }
    }
}

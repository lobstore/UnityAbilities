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

    public sealed class AbilityObjectMoveModuleRuntime : AbilityObjectModuleRuntime
    {
        private readonly Rigidbody _body;
        private readonly AbilityMoveData _data;

        public AbilityObjectMoveModuleRuntime(
            AbilityContext context,
            AbilityObject abilityObject,
            AbilityMoveData data) : base(context, abilityObject)
        {
            _data = data;
            _body = RequireRigidbody();
        }

        public override void PhysicsUpdate(float deltaTime)
        {
            var velocity = _body.linearVelocity;
            var maxSpeed = Mathf.Max(0f, _data.maxSpeed);

            if (velocity.sqrMagnitude < maxSpeed * maxSpeed)
                _body.AddForce(AbilityObject.transform.forward * _data.acceleration, ForceMode.Acceleration);
            else
                _body.AddForce(-velocity * Mathf.Max(0f, _data.deceleration), ForceMode.Acceleration);
        }
    }

    [Serializable]
    public class AbilityObjectMoveModuleDefinition : AbilityObjectModuleDefinition
    {
        [SerializeField] private AbilityMoveData data = new AbilityMoveData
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
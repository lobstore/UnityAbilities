using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityObjectGuidanceData
    {
        public float smoothingRotation;
        public GuidanceType guidanceType;

        public enum GuidanceType
        {
            Target,
            Position,
            CasterForward
        }
    }

    public sealed class AbilityObjectGuidanceModuleRuntime : AbilityObjectModuleRuntime
    {
        private readonly Rigidbody _body;
        private readonly AbilityObjectGuidanceData _data;
        private readonly Vector3 _casterForward;

        public AbilityObjectGuidanceModuleRuntime(
            AbilityContext context,
            AbilityObject abilityObject,
            AbilityObjectGuidanceData data) : base(context, abilityObject)
        {
            _data = data;
            _body = RequireRigidbody();
            _casterForward = context.Caster.transform.forward;
        }

        public override void PhysicsUpdate(float deltaTime)
        {
            var direction = GetTargetDirection();
            if (direction.sqrMagnitude <= 0.0001f)
                return;

            var targetRotation = Quaternion.LookRotation(direction);
            var factor = Mathf.Max(0f, _data.smoothingRotation) * deltaTime;
            _body.MoveRotation(Quaternion.Slerp(_body.rotation, targetRotation, factor));
        }

        private Vector3 GetTargetDirection()
        {
            var targeting = Context.TargetingData;

            switch (_data.guidanceType)
            {
                case AbilityObjectGuidanceData.GuidanceType.Target:
                    if (targeting?.Targets == null)
                        return Vector3.zero;

                    foreach (var target in targeting.Targets)
                    {
                        if (target != null)
                            return target.transform.position - AbilityObject.transform.position;
                    }

                    return Vector3.zero;

                case AbilityObjectGuidanceData.GuidanceType.Position:
                    return targeting != null
                        ? targeting.Position - AbilityObject.transform.position
                        : Vector3.zero;

                case AbilityObjectGuidanceData.GuidanceType.CasterForward:
                    return _casterForward;

                default:
                    return Vector3.zero;
            }
        }
    }

    [Serializable]
    public class AbilityObjectGuidanceModuleDefinition : AbilityObjectModuleDefinition
    {
        [SerializeField] private AbilityObjectGuidanceData data = new AbilityObjectGuidanceData
        {
            smoothingRotation = 2
        };

        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            return new AbilityObjectGuidanceModuleRuntime(context, abilityObject, data);
        }
    }
}
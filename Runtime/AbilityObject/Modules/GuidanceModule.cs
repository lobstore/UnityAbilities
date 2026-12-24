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

    public class AbilityObjectGuidanceModuleRuntime : AbilityObjectModuleRuntime
    {
        private readonly Rigidbody _rigidbody;
        private readonly AbilityObjectGuidanceData _data;
        private readonly Vector3 _casterForward;

        public AbilityObjectGuidanceModuleRuntime(
            AbilityContext context,
            AbilityObject abilityObject,
            AbilityObjectGuidanceData data)
            : base(context, abilityObject)
        {
            _data = data;

            if (abilityObject == null)
            {
                Debug.LogError("Guidance module requires an AbilityObject.");
                return;
            }

            _rigidbody = abilityObject.GetComponent<Rigidbody>();
            if (_rigidbody == null)
            {
                Debug.LogError("Guidance module requires a Rigidbody on " + abilityObject.name + ".", abilityObject);
                return;
            }

            _rigidbody.isKinematic = false;
            _casterForward = context != null && context.Caster != null
                ? context.Caster.transform.forward
                : abilityObject.transform.forward;
        }

        public override void PhysicsUpdate(float deltaTime)
        {
            if (_rigidbody == null || AbilityObject == null || Context == null)
                return;

            Vector3 targetDirection;
            AbilityTargetingData targetingData = Context.TargetingData;

            switch (_data.guidanceType)
            {
                case AbilityObjectGuidanceData.GuidanceType.Target:
                {
                    if (targetingData?.Targets == null)
                        return;

                    GameObject target = null;
                    for (int i = 0; i < targetingData.Targets.Count; i++)
                    {
                        if (targetingData.Targets[i] != null)
                        {
                            target = targetingData.Targets[i];
                            break;
                        }
                    }

                    if (target == null)
                        return;

                    targetDirection = target.transform.position - AbilityObject.transform.position;
                    break;
                }

                case AbilityObjectGuidanceData.GuidanceType.Position:
                    if (targetingData == null)
                        return;

                    targetDirection = targetingData.Position - AbilityObject.transform.position;
                    break;

                case AbilityObjectGuidanceData.GuidanceType.CasterForward:
                    targetDirection = _casterForward;
                    if (Context.Caster != null)
                        targetDirection = Context.Caster.transform.forward;
                    break;

                default:
                    return;
            }

            if (targetDirection.sqrMagnitude <= 0.0001f)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(
                targetDirection.normalized,
                AbilityObject.transform.up);

            float interpolation = Mathf.Clamp01(Mathf.Max(0f, _data.smoothingRotation) * deltaTime);
            _rigidbody.MoveRotation(Quaternion.Slerp(_rigidbody.rotation, targetRotation, interpolation));
        }
    }

    [Serializable]
    public class AbilityObjectGuidanceModuleDefinition : AbilityObjectModuleDefinition
    {
        [SerializeField]
        private AbilityObjectGuidanceData data = new AbilityObjectGuidanceData
        {
            smoothingRotation = 2f
        };

        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            return new AbilityObjectGuidanceModuleRuntime(context, abilityObject, data);
        }
    }
}

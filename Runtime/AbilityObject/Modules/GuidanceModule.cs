using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityObjectGuidanceData
    {
        [Min(0f)] public float smoothingRotation;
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
            AbilityObjectGuidanceData data) : base(context, abilityObject)
        {
            _data = data;
            _rigidbody = abilityObject.GetComponent<Rigidbody>();
            if (_rigidbody == null)
                throw new InvalidOperationException(
                    $"'{nameof(AbilityObjectGuidanceModuleRuntime)}' requires a Rigidbody on '{abilityObject.name}'.");

            if (float.IsNaN(data.smoothingRotation) ||
                float.IsInfinity(data.smoothingRotation) ||
                data.smoothingRotation < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(data), "Rotation smoothing must be finite and non-negative.");
            }

            _rigidbody.isKinematic = false;
            _casterForward = context.Caster.transform.forward;
        }

        public override void PhysicsUpdate(float deltaTime)
        {
            if (_rigidbody == null)
                return;

            Vector3 direction;
            AbilityTargetingData targetingData = Context.TargetingData;

            switch (_data.guidanceType)
            {
                case AbilityObjectGuidanceData.GuidanceType.Target:
                    if (targetingData?.Targets == null || targetingData.Targets.Count == 0)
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

                    direction = target.transform.position - AbilityObject.transform.position;
                    break;

                case AbilityObjectGuidanceData.GuidanceType.Position:
                    if (targetingData == null)
                        return;

                    direction = targetingData.Position - AbilityObject.transform.position;
                    break;

                case AbilityObjectGuidanceData.GuidanceType.CasterForward:
                    direction = _casterForward;
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (direction.sqrMagnitude <= Mathf.Epsilon)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
            float interpolation = _data.smoothingRotation <= 0f
                ? 1f
                : 1f - Mathf.Exp(-_data.smoothingRotation * Mathf.Max(0f, deltaTime));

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

        public override string ValidationError
        {
            get
            {
                if (!Enum.IsDefined(typeof(AbilityObjectGuidanceData.GuidanceType), data.guidanceType))
                    return "Guidance type is invalid.";

                if (float.IsNaN(data.smoothingRotation) ||
                    float.IsInfinity(data.smoothingRotation) ||
                    data.smoothingRotation < 0f)
                {
                    return "Rotation smoothing must be finite and non-negative.";
                }

                return null;
            }
        }

        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            if (!string.IsNullOrEmpty(ValidationError))
                throw new InvalidOperationException(ValidationError);

            return new AbilityObjectGuidanceModuleRuntime(context, abilityObject, data);
        }
    }
}
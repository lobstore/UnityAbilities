using System;
using System.Collections.Generic;
using System.Text;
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
        Rigidbody rb;
        AbilityObjectGuidanceData _data;
        Vector3 casterForward;
        public AbilityObjectGuidanceModuleRuntime(AbilityContext context, AbilityObject abilityObject, AbilityObjectGuidanceData data) : base(context, abilityObject)
        {
            _data = data;
            rb = AbilityObject.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            casterForward = context.Caster.transform.forward;
        }
        public override void PhysicsUpdate(float deltaTime)
        {
            base.PhysicsUpdate(deltaTime);
            var targetingData = Context.TargetingData;
            Vector3 targetDirection = AbilityObject.transform.forward;
            switch (_data.guidanceType)
            {
                case AbilityObjectGuidanceData.GuidanceType.Target:
                    if (targetingData == null)
                    {
                        Debug.LogWarning("GuidanceType is Target but TargetingData is null");
                        return;
                    }
                    if (targetingData.Targets != null && targetingData.Targets.Count > 0)
                    {
                        targetDirection = (targetingData.Targets[0].transform.position - AbilityObject.transform.position).normalized;
                    }
                    break;
                case AbilityObjectGuidanceData.GuidanceType.Position:
                    if (targetingData == null)
                    {
                        Debug.LogWarning("GuidanceType is Position but TargetingData is null");
                        return;
                    }
                    targetDirection = (targetingData.Position - AbilityObject.transform.position).normalized;
                    break;
                case AbilityObjectGuidanceData.GuidanceType.CasterForward:
                    if (Context.Caster == null)
                    {
                        Debug.LogWarning("GuidanceType is CasterForward but Caster is null");
                        return;
                    }
                    targetDirection = casterForward;
                    break;
            }
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, Quaternion.LookRotation(targetDirection), _data.smoothingRotation * deltaTime));
        }
    }
    [Serializable]
    public class AbilityObjectGuidanceModuleDefinition : AbilityObjectModuleDefinition
    {
        [SerializeField]
        AbilityObjectGuidanceData data = new()
        {
            smoothingRotation = 2
        };
        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            return new AbilityObjectGuidanceModuleRuntime(context, abilityObject, data);
        }
    }
}

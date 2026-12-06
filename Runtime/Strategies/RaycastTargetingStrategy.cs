using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Continuously raycasts from the caster's aim direction.
    /// By default the phase exits as soon as a valid target is acquired.
    /// </summary>
    [Serializable]
    public sealed class RaycastTargetingStrategy : AbilityTargetingStrategy
    {
        [SerializeField] private Vector3 originOffset = new Vector3(0f, 1f, 0f);
        [SerializeField, Min(0f)] private float maxDistance = 100f;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;
        [SerializeField] private bool resolveTransformRoot = true;
        [SerializeField] private bool exitWhenTargetAcquired = true;

        public override AbilityTargetingData CreateTargetingData(AbilityContext context)
        {
            return CreateDefaultTargetingData(context);
        }

        public override void UpdateTargetingData(
            AbilityContext context,
            AbilityTargetingData data,
            float deltaTime)
        {
            if (context == null || data == null)
                return;

            Transform casterTransform = context.Caster != null ? context.Caster.transform : null;
            Vector3 origin = casterTransform != null
                ? casterTransform.TransformPoint(originOffset)
                : data.Position;

            Vector3 direction = data.Direction;
            if (direction.sqrMagnitude <= 0.0001f && casterTransform != null)
                direction = casterTransform.forward;

            if (direction.sqrMagnitude <= 0.0001f)
                direction = Vector3.forward;

            direction.Normalize();

            List<GameObject> targets = new List<GameObject>();
            if (data.CandidateTargets != null)
                targets.AddRange(data.CandidateTargets);

            RaycastHit[] hits = Physics.RaycastAll(
                origin,
                direction,
                Mathf.Max(0f, maxDistance),
                targetLayers,
                triggerInteraction);

            Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

            for (int i = 0; i < hits.Length; i++)
            {
                GameObject candidate = ResolveTarget(hits[i].collider, resolveTransformRoot);
                if (candidate == null || IsCasterOrChild(context.Caster, candidate))
                    continue;

                targets.Add(candidate);
                data.SetAim(hits[i].point, direction);
                break;
            }

            data.SetResolvedTargets(targets);
        }

        public override bool ShouldExitPhase(AbilityContext context, AbilityTargetingData data)
        {
            return data != null &&
                   (data.IsConfirmed || (exitWhenTargetAcquired && data.PrimaryTarget != null));
        }

        private static bool IsCasterOrChild(GameObject caster, GameObject candidate)
        {
            return caster != null &&
                   (candidate == caster || candidate.transform.IsChildOf(caster.transform));
        }

        private static GameObject ResolveTarget(Collider collider, bool resolveTransformRoot)
        {
            if (collider == null)
                return null;

            Rigidbody body = collider.attachedRigidbody;
            if (body != null)
                return body.gameObject;

            return resolveTransformRoot
                ? collider.transform.root.gameObject
                : collider.gameObject;
        }
    }
}

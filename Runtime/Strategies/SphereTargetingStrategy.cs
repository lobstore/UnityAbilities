using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Finds all colliders within a sphere and writes the result into targeting data.
    /// The phase can end after the first scan, on target acquisition, or on confirmation.
    /// </summary>
    [System.Serializable]
    public sealed class SphereTargetingStrategy : AbilityTargetingStrategy
    {
        public enum CenterType { Caster, AimPosition }

        [SerializeField, Min(0f)] private float radius = 8f;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField] private CenterType center = CenterType.Caster;
        [SerializeField] private Vector3 offset;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;
        [SerializeField] private bool resolveTransformRoot;
        [SerializeField] private bool exitAfterFirstScan = true;
        [SerializeField] private bool exitWhenTargetAcquired;

        private sealed class SphereTargetingData : AbilityTargetingData
        {
            public bool HasScanned;
            public SphereTargetingData(GameObject caster) : base(caster) { }
        }

        public override AbilityTargetingData CreateTargetingData(AbilityContext context)
        {
            AbilityTargetingData source = CreateDefaultTargetingData(context);
            SphereTargetingData data = new SphereTargetingData(context != null ? context.Caster : null);
            data.SetAim(source.Position, source.Direction);
            data.SetCandidateTargets(source.CandidateTargets);
            return data;
        }

        public override void UpdateTargetingData(
            AbilityContext context,
            AbilityTargetingData data,
            float deltaTime)
        {
            if (context == null || data == null)
                return;

            Vector3 centerPosition = center == CenterType.AimPosition
                ? data.Position
                : (context.Caster != null ? context.Caster.transform.position : data.Position);

            List<GameObject> targets = new List<GameObject>();
            if (data.CandidateTargets != null)
                targets.AddRange(data.CandidateTargets);

            Collider[] hits = Physics.OverlapSphere(
                centerPosition + offset,
                Mathf.Max(0f, radius),
                targetLayers,
                triggerInteraction);

            for (int i = 0; i < hits.Length; i++)
            {
                GameObject candidate = ResolveTarget(hits[i], resolveTransformRoot);
                if (candidate == null || IsCasterOrChild(context.Caster, candidate))
                    continue;

                targets.Add(candidate);
            }

            data.SetResolvedTargets(targets);

            SphereTargetingData sphereData = data as SphereTargetingData;
            if (sphereData != null)
                sphereData.HasScanned = true;
        }

        public override bool ShouldExitPhase(AbilityContext context, AbilityTargetingData data)
        {
            if (data == null)
                return false;

            if (data.IsConfirmed || (exitWhenTargetAcquired && data.PrimaryTarget != null))
                return true;

            SphereTargetingData sphereData = data as SphereTargetingData;
            return exitAfterFirstScan && sphereData != null && sphereData.HasScanned;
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

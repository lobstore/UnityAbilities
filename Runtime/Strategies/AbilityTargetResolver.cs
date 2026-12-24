using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Runtime contract for resolving a ray or a selected GameObject into a targeting result.
    /// Custom resolvers can integrate faction, ownership, visibility or gameplay-specific rules.
    /// </summary>
    public interface IAbilityTargetResolver
    {
        bool TryResolveRay(
            Ray ray,
            out AbilityTargetingResult result,
            out string error);

        bool TryResolveSelected(
            GameObject selectedObject,
            out AbilityTargetingResult result,
            out string error);
    }

    [Serializable]
    public abstract class AbilityTargetResolverDefinition
    {
        public abstract IAbilityTargetResolver Create(GameObject caster);
    }

    /// <summary>
    /// Configurable Physics resolver. Assign this definition to a Raycast or Selected strategy
    /// through its SerializeReference field to require AbilityTargetable components.
    /// </summary>
    [Serializable]
    public sealed class PhysicsAbilityTargetResolverDefinition : AbilityTargetResolverDefinition
    {
        [SerializeField, Min(0.01f)] private float maxDistance = 100f;
        [SerializeField] private LayerMask layerMask = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;
        [SerializeField] private bool requireTargetable = true;
        [SerializeField] private bool excludeCaster = true;

        public override IAbilityTargetResolver Create(GameObject caster)
        {
            return new PhysicsAbilityTargetResolver(
                caster,
                maxDistance,
                layerMask,
                triggerInteraction,
                requireTargetable,
                excludeCaster);
        }
    }

    /// <summary>
    /// Unity Physics implementation shared by Raycast and Selected targeting.
    /// Legacy strategy configuration defaults to allowing unmarked colliders;
    /// the resolver definition can opt into strict AbilityTargetable-only selection.
    /// </summary>
    public sealed class PhysicsAbilityTargetResolver : IAbilityTargetResolver
    {
        private readonly GameObject _caster;
        private readonly float _maxDistance;
        private readonly LayerMask _layerMask;
        private readonly QueryTriggerInteraction _triggerInteraction;
        private readonly bool _requireTargetable;
        private readonly bool _excludeCaster;

        public PhysicsAbilityTargetResolver(GameObject caster)
            : this(
                caster,
                100f,
                (LayerMask)~0,
                QueryTriggerInteraction.Ignore,
                requireTargetable: false,
                excludeCaster: true)
        {
        }

        public PhysicsAbilityTargetResolver(
            GameObject caster,
            float maxDistance,
            LayerMask layerMask,
            QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore,
            bool requireTargetable = false,
            bool excludeCaster = true)
        {
            _caster = caster;
            _maxDistance = Mathf.Max(0.01f, maxDistance);
            _layerMask = layerMask;
            _triggerInteraction = triggerInteraction;
            _requireTargetable = requireTargetable;
            _excludeCaster = excludeCaster;
        }

        public bool TryResolveRay(
            Ray ray,
            out AbilityTargetingResult result,
            out string error)
        {
            result = null;

            float directionLength = ray.direction.sqrMagnitude;
            if (!IsFinite(ray.origin.x) || !IsFinite(ray.origin.y) ||
                !IsFinite(ray.origin.z) || !IsFinite(directionLength) ||
                directionLength <= 0.000001f)
            {
                error = "The targeting ray has an invalid origin or direction.";
                return false;
            }

            ray = new Ray(ray.origin, ray.direction / Mathf.Sqrt(directionLength));
            RaycastHit[] hits = Physics.RaycastAll(
                ray,
                _maxDistance,
                _layerMask,
                _triggerInteraction);

            if (hits == null || hits.Length == 0)
            {
                error = "The aim ray did not hit anything within " + _maxDistance + " units.";
                return false;
            }

            Array.Sort(hits, CompareHits);
            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit hit = hits[i];
                if (hit.collider == null)
                    continue;

                // Ignore the caster's own colliders, but keep other colliders as occluders.
                if (_excludeCaster && IsCasterHierarchy(hit.collider.transform))
                    continue;

                if (!TryResolveCandidate(
                    hit.collider.gameObject,
                    out IAbilityTarget target,
                    out error))
                {
                    return false;
                }

                result = new AbilityTargetingResult(
                    hit.point,
                    hit.normal,
                    new[] { target.TargetObject },
                    hit.distance,
                    hit.collider);
                error = null;
                return true;
            }

            error = "The aim ray did not hit a valid target within " + _maxDistance + " units.";
            return false;
        }

        public bool TryResolveSelected(
            GameObject selectedObject,
            out AbilityTargetingResult result,
            out string error)
        {
            result = null;

            if (selectedObject == null)
            {
                error = "No GameObject is selected.";
                return false;
            }

            if (!TryResolveCandidate(selectedObject, out IAbilityTarget target, out error))
                return false;

            Transform targetTransform = target.TargetTransform;
            result = new AbilityTargetingResult(
                targetTransform.position,
                targetTransform.up,
                new[] { target.TargetObject });
            error = null;
            return true;
        }

        private bool TryResolveCandidate(
            GameObject candidate,
            out IAbilityTarget target,
            out string error)
        {
            target = FindTargetContract(candidate);
            if (target != null)
            {
                if (target.TargetObject == null || target.TargetTransform == null)
                {
                    error = "The resolved IAbilityTarget has no TargetObject or TargetTransform.";
                    target = null;
                    return false;
                }

                if (!target.IsValidTarget(_caster))
                {
                    error = "The selected target is not valid for this caster.";
                    target = null;
                    return false;
                }

                if (_excludeCaster && IsCasterHierarchy(target.TargetObject.transform))
                {
                    error = "The caster cannot target itself with this targeting strategy.";
                    target = null;
                    return false;
                }

                error = null;
                return true;
            }

            if (_requireTargetable)
            {
                error = "The selected object has no active IAbilityTarget component.";
                return false;
            }

            if (_excludeCaster && IsCasterHierarchy(candidate.transform))
            {
                error = "The caster cannot target itself with this targeting strategy.";
                return false;
            }

            target = new DirectGameObjectAbilityTarget(candidate);
            if (!target.IsValidTarget(_caster))
            {
                error = "The selected GameObject is inactive or is not valid for this caster.";
                target = null;
                return false;
            }

            error = null;
            return true;
        }

        private static IAbilityTarget FindTargetContract(GameObject candidate)
        {
            MonoBehaviour[] behaviours = candidate.GetComponentsInParent<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IAbilityTarget target)
                    return target;
            }

            return null;
        }

        private bool IsCasterHierarchy(Transform candidate)
        {
            if (_caster == null || candidate == null)
                return false;

            Transform casterTransform = _caster.transform;
            return candidate == casterTransform || candidate.IsChildOf(casterTransform);
        }

        private static int CompareHits(RaycastHit left, RaycastHit right)
        {
            return left.distance.CompareTo(right.distance);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private sealed class DirectGameObjectAbilityTarget : IAbilityTarget
        {
            private readonly GameObject _target;

            public DirectGameObjectAbilityTarget(GameObject target)
            {
                _target = target;
            }

            public GameObject TargetObject => _target;
            public Transform TargetTransform => _target != null ? _target.transform : null;

            public bool IsValidTarget(GameObject caster)
            {
                if (_target == null || !_target.activeInHierarchy)
                    return false;

                if (caster == null)
                    return true;

                Transform targetTransform = _target.transform;
                Transform casterTransform = caster.transform;
                return targetTransform != casterTransform && !targetTransform.IsChildOf(casterTransform);
            }
        }
    }
}

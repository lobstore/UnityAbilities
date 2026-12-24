using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public abstract class AbilityTargetingStrategyDefinition
    {
        public abstract AbilityTargetingStrategyRuntime Create(AbilityContext context);
    }

    /// <summary>
    /// A targeting strategy resolves input into execution-scoped targeting
    /// data. Input commands are delivered through AbilityRuntime, not polled from
    /// Unity's global Input API or from project-specific provider implementations.
    /// </summary>
    public abstract class AbilityTargetingStrategyRuntime
    {
        protected AbilityContext Context { get; }

        public virtual bool RequiresResolution => false;
        public virtual bool RequiresConfirmation => false;
        public virtual bool IsComplete => false;

        protected AbilityTargetingStrategyRuntime(AbilityContext context)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public virtual void Enter() { }
        public virtual void Update() { }
        public virtual void Exit() { }

        /// <summary>
        /// Preferred immutable-result API. The default bridge keeps existing custom
        /// strategies that override the legacy AbilityTargetingData method working.
        /// </summary>
        public virtual bool TryResolveResult(
            AbilityTargetingSession input,
            out AbilityTargetingResult result,
            out string error)
        {
            result = null;
            if (!TryResolve(input, out AbilityTargetingData legacyData, out error) ||
                legacyData == null)
                return false;

            result = AbilityTargetingResult.FromAbilityTargetingData(legacyData);
            return result != null;
        }

        /// <summary>
        /// Legacy extension point. New strategies should override TryResolveResult.
        /// </summary>
        public virtual bool TryResolve(
            AbilityTargetingSession input,
            out AbilityTargetingData targetingData,
            out string error)
        {
            targetingData = null;
            error = "This targeting strategy does not accept confirmation input.";
            return false;
        }
    }

    /// <summary>
    /// Does not create TargetingData. The Targeting phase follows its regular exit
    /// rule; set the phase duration to zero for an immediate transition.
    /// </summary>
    [Serializable]
    public sealed class NoTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new NoTargetingStrategyRuntime(context);
        }
    }

    public sealed class NoTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        public NoTargetingStrategyRuntime(AbilityContext context) : base(context) { }

        public override void Enter()
        {
            Context.SetTargetingData(null);
        }
    }

    /// <summary>Immediately targets the caster itself.</summary>
    [Serializable]
    public sealed class SelfTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new SelfTargetingStrategyRuntime(context);
        }
    }

    public sealed class SelfTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        public override bool RequiresResolution => true;
        public override bool IsComplete => Context.TargetingResult != null;

        public SelfTargetingStrategyRuntime(AbilityContext context) : base(context) { }

        public override void Enter()
        {
            if (Context.Caster == null)
                throw new InvalidOperationException("Self-targeting cannot resolve because the caster no longer exists.");

            Transform casterTransform = Context.Caster.transform;
            Context.SetTargetingResult(new AbilityTargetingResult(
                casterTransform.position,
                casterTransform.up,
                new[] { Context.Caster }));
        }
    }

    /// <summary>
    /// Waits for SetTargetingData() to be called on AbilityRuntime/AbilityContext.
    /// This is the preferred strategy when an AI has already selected a target.
    /// </summary>
    [Serializable]
    public sealed class ExternalTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new ExternalTargetingStrategyRuntime(context);
        }
    }

    public sealed class ExternalTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        public override bool RequiresResolution => true;
        public override bool IsComplete => Context.TargetingData != null;

        public ExternalTargetingStrategyRuntime(AbilityContext context) : base(context) { }
    }

    /// <summary>Uses the currently selected GameObject after an explicit confirmation.</summary>
    [Serializable]
    public sealed class SelectedTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        [SerializeReference] private AbilityTargetResolverDefinition resolverDefinition;

        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            IAbilityTargetResolver resolver = resolverDefinition != null
                ? resolverDefinition.Create(context.Caster)
                : new PhysicsAbilityTargetResolver(context.Caster);

            if (resolver == null)
                throw new InvalidOperationException("The selected-target resolver definition returned null.");

            return new SelectedTargetingStrategyRuntime(context, resolver);
        }
    }

    public sealed class SelectedTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        private readonly IAbilityTargetResolver _resolver;

        public override bool RequiresResolution => true;
        public override bool RequiresConfirmation => true;
        public override bool IsComplete => Context.TargetingResult != null;

        public SelectedTargetingStrategyRuntime(AbilityContext context)
            : this(context, new PhysicsAbilityTargetResolver(context != null ? context.Caster : null)) { }

        public SelectedTargetingStrategyRuntime(
            AbilityContext context,
            IAbilityTargetResolver resolver)
            : base(context)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        public override bool TryResolveResult(
            AbilityTargetingSession input,
            out AbilityTargetingResult result,
            out string error)
        {
            result = null;
            if (input == null || !input.TryGetSelectedTarget(out GameObject target))
            {
                error = "No valid GameObject is selected. Select a target and confirm again.";
                return false;
            }

            return _resolver.TryResolveSelected(target, out result, out error);
        }

        public override bool TryResolve(
            AbilityTargetingSession input,
            out AbilityTargetingData targetingData,
            out string error)
        {
            bool success = TryResolveResult(input, out AbilityTargetingResult result, out error);
            targetingData = success && result != null ? result.ToAbilityTargetingData() : null;
            return success;
        }
    }

    /// <summary>
    /// Resolves the first collider hit by the supplied aim ray when the player or
    /// AI explicitly confirms the current aim.
    /// </summary>
    [Serializable]
    public sealed class RaycastTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        [SerializeField, Min(0.01f)] private float maxDistance = 100f;
        [SerializeField] private LayerMask layerMask = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;
        [SerializeReference] private AbilityTargetResolverDefinition resolverDefinition;

        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            IAbilityTargetResolver resolver = resolverDefinition != null
                ? resolverDefinition.Create(context.Caster)
                : new PhysicsAbilityTargetResolver(
                    context.Caster,
                    Mathf.Max(0.01f, maxDistance),
                    layerMask,
                    triggerInteraction,
                    requireTargetable: false,
                    excludeCaster: true);

            if (resolver == null)
                throw new InvalidOperationException("The raycast resolver definition returned null.");

            return new RaycastTargetingStrategyRuntime(
                context,
                Mathf.Max(0.01f, maxDistance),
                layerMask,
                triggerInteraction,
                resolver);
        }
    }

    public sealed class RaycastTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        private readonly float _maxDistance;
        private readonly LayerMask _layerMask;
        private readonly QueryTriggerInteraction _triggerInteraction;
        private readonly IAbilityTargetResolver _resolver;

        public override bool RequiresResolution => true;
        public override bool RequiresConfirmation => true;
        public override bool IsComplete => Context.TargetingResult != null;

        public RaycastTargetingStrategyRuntime(
            AbilityContext context,
            float maxDistance,
            LayerMask layerMask,
            QueryTriggerInteraction triggerInteraction)
            : this(
                context,
                maxDistance,
                layerMask,
                triggerInteraction,
                new PhysicsAbilityTargetResolver(
                    context != null ? context.Caster : null,
                    maxDistance,
                    layerMask,
                    triggerInteraction,
                    requireTargetable: false,
                    excludeCaster: true))
        {
        }

        public RaycastTargetingStrategyRuntime(
            AbilityContext context,
            float maxDistance,
            LayerMask layerMask,
            QueryTriggerInteraction triggerInteraction,
            IAbilityTargetResolver resolver)
            : base(context)
        {
            _maxDistance = Mathf.Max(0.01f, maxDistance);
            _layerMask = layerMask;
            _triggerInteraction = triggerInteraction;
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        public override bool TryResolveResult(
            AbilityTargetingSession input,
            out AbilityTargetingResult result,
            out string error)
        {
            result = null;
            if (input == null || !input.TryGetAimRay(out Ray ray))
            {
                error = "No aim ray has been supplied. Update the aim ray and confirm again.";
                return false;
            }

            return _resolver.TryResolveRay(ray, out result, out error);
        }

        public override bool TryResolve(
            AbilityTargetingSession input,
            out AbilityTargetingData targetingData,
            out string error)
        {
            bool success = TryResolveResult(input, out AbilityTargetingResult result, out error);
            targetingData = success && result != null ? result.ToAbilityTargetingData() : null;
            return success;
        }
    }

    /// <summary>
    /// Places an ability at the intersection of the supplied aim ray and a
    /// configurable world-space plane. Players and AI use the same runtime API.
    /// </summary>
    [Serializable]
    public sealed class PlanePlacementTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        [SerializeField] private Vector3 planePoint = Vector3.zero;
        [SerializeField] private Vector3 planeNormal = Vector3.up;
        [SerializeField, Min(0.01f)] private float maxDistance = 1000f;

        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            Vector3 normal = planeNormal.sqrMagnitude > 0.0001f
                ? planeNormal.normalized
                : Vector3.up;

            return new PlanePlacementTargetingStrategyRuntime(
                context,
                planePoint,
                normal,
                Mathf.Max(0.01f, maxDistance));
        }
    }

    public sealed class PlanePlacementTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        private readonly Vector3 _planePoint;
        private readonly Vector3 _planeNormal;
        private readonly float _maxDistance;

        public override bool RequiresResolution => true;
        public override bool RequiresConfirmation => true;
        public override bool IsComplete => Context.TargetingResult != null;

        public PlanePlacementTargetingStrategyRuntime(
            AbilityContext context,
            Vector3 planePoint,
            Vector3 planeNormal,
            float maxDistance)
            : base(context)
        {
            _planePoint = planePoint;
            _planeNormal = planeNormal.sqrMagnitude > 0.0001f
                ? planeNormal.normalized
                : Vector3.up;
            _maxDistance = Mathf.Max(0.01f, maxDistance);
        }

        public override bool TryResolveResult(
            AbilityTargetingSession input,
            out AbilityTargetingResult result,
            out string error)
        {
            result = null;

            if (input == null || !input.TryGetAimRay(out Ray ray))
            {
                error = "No aim ray has been supplied. Update the aim ray and confirm again.";
                return false;
            }

            Plane plane = new Plane(_planeNormal, _planePoint);
            if (!plane.Raycast(ray, out float distance) ||
                distance < 0f ||
                distance > _maxDistance)
            {
                error = "The aim ray does not intersect the placement plane within " + _maxDistance + " units.";
                return false;
            }

            result = new AbilityTargetingResult(
                ray.GetPoint(distance),
                _planeNormal,
                new GameObject[0],
                distance);
            error = null;
            return true;
        }

        public override bool TryResolve(
            AbilityTargetingSession input,
            out AbilityTargetingData targetingData,
            out string error)
        {
            bool success = TryResolveResult(input, out AbilityTargetingResult result, out error);
            targetingData = success && result != null ? result.ToAbilityTargetingData() : null;
            return success;
        }
    }
}

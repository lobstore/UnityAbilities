using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Input abstraction shared by player controls and AI.
    /// Implementations may read a camera/input system or provide rays and targets
    /// computed by an AI perception/planning system.
    /// </summary>
    public interface IAbilityTargetingInputProvider
    {
        bool TryGetAimRay(GameObject caster, out Ray ray);
        bool TryGetSelectedTarget(GameObject caster, out GameObject target);
        bool ConsumeConfirmation();
    }

    /// <summary>
    /// A small mutable adapter useful for AI and for bridging project input.
    /// Producers update the ray/target and call Confirm() when the choice is ready.
    /// </summary>
    public sealed class AbilityTargetingInputBuffer : IAbilityTargetingInputProvider
    {
        private Ray _aimRay;
        private bool _hasAimRay;
        private GameObject _selectedTarget;
        private bool _confirmationRequested;

        public void SetAimRay(Ray ray)
        {
            _aimRay = ray;
            _hasAimRay = true;
        }

        public void SetSelectedTarget(GameObject target)
        {
            _selectedTarget = target;
        }

        public void Confirm()
        {
            _confirmationRequested = true;
        }

        public void Clear()
        {
            _hasAimRay = false;
            _selectedTarget = null;
            _confirmationRequested = false;
        }

        public bool TryGetAimRay(GameObject caster, out Ray ray)
        {
            ray = _aimRay;
            return _hasAimRay;
        }

        public bool TryGetSelectedTarget(GameObject caster, out GameObject target)
        {
            target = _selectedTarget;
            return target != null;
        }

        public bool ConsumeConfirmation()
        {
            bool confirmed = _confirmationRequested;
            _confirmationRequested = false;
            return confirmed;
        }
    }

    [Serializable]
    public abstract class AbilityTargetingStrategyDefinition
    {
        public abstract AbilityTargetingStrategyRuntime Create(AbilityContext context);
    }

    public abstract class AbilityTargetingStrategyRuntime
    {
        protected AbilityContext Context { get; }

        /// <summary>
        /// True when this strategy must produce a result before the Targeting
        /// phase can exit. False means the phase uses AbilityStateData's exit rule.
        /// </summary>
        public virtual bool RequiresResolution => false;
        public virtual bool IsComplete => false;

        protected AbilityTargetingStrategyRuntime(AbilityContext context)
        {
            Context = context;
        }

        public virtual void Enter() { }
        public virtual void Update() { }
        public virtual void Exit() { }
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
            // Do not leak data provided for a previous or pending target selection
            // into a phase explicitly configured as "no targeting".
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
        private bool _isComplete;

        public override bool RequiresResolution => true;
        public override bool IsComplete => _isComplete;

        public SelfTargetingStrategyRuntime(AbilityContext context) : base(context) { }

        public override void Enter()
        {
            if (Context.Caster == null)
            {
                Debug.LogError("Self-targeting failed because the caster is null.");
                _isComplete = true;
                return;
            }

            Transform casterTransform = Context.Caster.transform;
            Context.SetTargetingData(new AbilityTargetingData
            {
                Position = casterTransform.position,
                Normal = casterTransform.up,
                Targets = new List<GameObject> { Context.Caster }
            });
            _isComplete = true;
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

    /// <summary>Uses the target selected by the project's input/AI provider.</summary>
    [Serializable]
    public sealed class SelectedTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new SelectedTargetingStrategyRuntime(context);
        }
    }

    public sealed class SelectedTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        private bool _isComplete;

        public override bool RequiresResolution => true;
        public override bool IsComplete => _isComplete || Context.TargetingData != null;

        public SelectedTargetingStrategyRuntime(AbilityContext context) : base(context) { }

        public override void Update()
        {
            if (IsComplete)
            {
                _isComplete = true;
                return;
            }

            IAbilityTargetingInputProvider input = Context.TargetingInputProvider;
            if (input == null || !input.TryGetSelectedTarget(Context.Caster, out GameObject target))
                return;

            if (target == null || !input.ConsumeConfirmation())
                return;

            Transform targetTransform = target.transform;
            Context.SetTargetingData(new AbilityTargetingData
            {
                Position = targetTransform.position,
                Normal = targetTransform.up,
                Targets = new List<GameObject> { target }
            });
            _isComplete = true;
        }
    }

    /// <summary>
    /// Casts a ray supplied by the input/AI provider and resolves the hit object
    /// when the provider confirms the current aim ray.
    /// </summary>
    [Serializable]
    public sealed class RaycastTargetingStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        [SerializeField, Min(0.01f)] private float maxDistance = 100f;
        [SerializeField] private LayerMask layerMask = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new RaycastTargetingStrategyRuntime(
                context,
                Mathf.Max(0.01f, maxDistance),
                layerMask,
                triggerInteraction);
        }
    }

    public sealed class RaycastTargetingStrategyRuntime : AbilityTargetingStrategyRuntime
    {
        private readonly float _maxDistance;
        private readonly LayerMask _layerMask;
        private readonly QueryTriggerInteraction _triggerInteraction;
        private bool _isComplete;

        public override bool RequiresResolution => true;
        public override bool IsComplete => _isComplete || Context.TargetingData != null;

        public RaycastTargetingStrategyRuntime(
            AbilityContext context,
            float maxDistance,
            LayerMask layerMask,
            QueryTriggerInteraction triggerInteraction)
            : base(context)
        {
            _maxDistance = maxDistance;
            _layerMask = layerMask;
            _triggerInteraction = triggerInteraction;
        }

        public override void Update()
        {
            if (IsComplete)
            {
                _isComplete = true;
                return;
            }

            IAbilityTargetingInputProvider input = Context.TargetingInputProvider;
            if (input == null || !input.TryGetAimRay(Context.Caster, out Ray ray))
                return;

            if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                _maxDistance,
                _layerMask,
                _triggerInteraction))
                return;

            if (!input.ConsumeConfirmation() || hit.collider == null)
                return;

            Context.SetTargetingData(new AbilityTargetingData
            {
                Position = hit.point,
                Normal = hit.normal,
                Targets = new List<GameObject> { hit.collider.gameObject }
            });
            _isComplete = true;
        }
    }

    /// <summary>
    /// Places an ability at the intersection of the supplied aim ray and a
    /// configurable world-space plane. No Unity Input API is used, so an AI can
    /// provide its own ray and confirmation through the same interface.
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
        private bool _isComplete;

        public override bool RequiresResolution => true;
        public override bool IsComplete => _isComplete || Context.TargetingData != null;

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
            _maxDistance = maxDistance;
        }

        public override void Update()
        {
            if (IsComplete)
            {
                _isComplete = true;
                return;
            }

            IAbilityTargetingInputProvider input = Context.TargetingInputProvider;
            if (input == null || !input.TryGetAimRay(Context.Caster, out Ray ray))
                return;

            Plane plane = new Plane(_planeNormal, _planePoint);
            if (!plane.Raycast(ray, out float distance) || distance < 0f || distance > _maxDistance)
                return;

            if (!input.ConsumeConfirmation())
                return;

            Context.SetTargetingData(new AbilityTargetingData
            {
                Position = ray.GetPoint(distance),
                Normal = _planeNormal,
                Targets = new List<GameObject>()
            });
            _isComplete = true;
        }
    }
}

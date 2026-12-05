using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct EntityTargetingData
    {
        public LayerMask TargetLayers;

        [Min(0f)]
        public float SearchRadius;

        public AbilityTargetSearchOrigin SearchOrigin;
        public AbilityTargetSelectionMode SelectionMode;
        public TargetingConfirmationMode ConfirmationMode;
    }

    [Serializable]
    public sealed class EntityTargetingDefinition : AbilityTargetingStrategyDefinition
    {
        [SerializeField] private EntityTargetingData data = new EntityTargetingData
        {
            TargetLayers = ~0,
            SearchRadius = 10f,
            SearchOrigin = AbilityTargetSearchOrigin.Caster,
            SelectionMode = AbilityTargetSelectionMode.Radius,
            ConfirmationMode = TargetingConfirmationMode.Auto
        };

        public EntityTargetingData Data => data;

        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new EntityTargetingRuntime(context, data);
        }
    }

    public sealed class EntityTargetingRuntime : AbilityTargetingStrategyRuntime
    {
        private readonly EntityTargetingData _data;
        private readonly List<GameObject> _selectedTargets = new List<GameObject>();
        private readonly List<GameObject> _candidates = new List<GameObject>();

        public EntityTargetingRuntime(AbilityContext context, EntityTargetingData data)
            : base(context)
        {
            _data = data;
        }

        public override void Enter()
        {
            _selectedTargets.Clear();
            _candidates.Clear();
        }

        public override AbilityTargetingStatus Update()
        {
            IAbilityInputProvider input = Context.InputProvider;
            if (input == null)
                return AbilityTargetingStatus.Pending;

            Vector3 center = ResolveSearchCenter(input);
            RefreshCandidates(input, center);

            switch (_data.SelectionMode)
            {
                case AbilityTargetSelectionMode.Radius:
                    return UpdateRadiusSelection(input, center);

                case AbilityTargetSelectionMode.ClickSingle:
                    return UpdateSingleSelection(input, center);

                case AbilityTargetSelectionMode.ClickMultiple:
                    return UpdateMultipleSelection(input, center);

                default:
                    return AbilityTargetingStatus.Pending;
            }
        }

        private AbilityTargetingStatus UpdateRadiusSelection(
            IAbilityInputProvider input,
            Vector3 center)
        {
            CopyCandidatesToSelection();
            UpdateTargetingData(center);

            if (_selectedTargets.Count == 0)
                return AbilityTargetingStatus.Pending;

            return IsConfirmationSatisfied(input)
                ? AbilityTargetingStatus.Completed
                : AbilityTargetingStatus.Pending;
        }

        private AbilityTargetingStatus UpdateSingleSelection(
            IAbilityInputProvider input,
            Vector3 center)
        {
            if (input.TryGetClickedTarget(out GameObject clickedTarget))
            {
                GameObject target = FindCandidate(clickedTarget);
                if (target != null)
                {
                    _selectedTargets.Clear();
                    _selectedTargets.Add(target);
                }
            }

            UpdateTargetingData(center);

            if (_selectedTargets.Count == 0)
                return AbilityTargetingStatus.Pending;

            return IsConfirmationSatisfied(input)
                ? AbilityTargetingStatus.Completed
                : AbilityTargetingStatus.Pending;
        }

        private AbilityTargetingStatus UpdateMultipleSelection(
            IAbilityInputProvider input,
            Vector3 center)
        {
            // Multi-selection always needs an explicit finish action. Auto would
            // otherwise have no deterministic point at which selection is complete.
            if (input.TryGetClickedTarget(out GameObject clickedTarget))
            {
                GameObject target = FindCandidate(clickedTarget);
                if (target != null)
                {
                    if (_selectedTargets.Contains(target))
                        _selectedTargets.Remove(target);
                    else
                        _selectedTargets.Add(target);
                }
            }

            _selectedTargets.RemoveAll(target => target == null);
            UpdateTargetingData(center);

            return _selectedTargets.Count > 0 && input.IsTargetConfirmed
                ? AbilityTargetingStatus.Completed
                : AbilityTargetingStatus.Pending;
        }

        private bool IsConfirmationSatisfied(IAbilityInputProvider input)
        {
            return _data.ConfirmationMode == TargetingConfirmationMode.Auto ||
                   input.IsTargetConfirmed;
        }

        private Vector3 ResolveSearchCenter(IAbilityInputProvider input)
        {
            Transform searchTransform = null;

            if (_data.SearchOrigin == AbilityTargetSearchOrigin.Origin)
                searchTransform = input.Origin;

            if (searchTransform == null && Context.Caster != null)
                searchTransform = Context.Caster.transform;

            return searchTransform != null ? searchTransform.position : Vector3.zero;
        }

        private void RefreshCandidates(IAbilityInputProvider input, Vector3 center)
        {
            _candidates.Clear();

            IReadOnlyList<GameObject> found = input.FindTargets(
                center,
                Mathf.Max(0f, _data.SearchRadius),
                _data.TargetLayers);

            if (found == null)
                return;

            for (int i = 0; i < found.Count; i++)
            {
                GameObject target = AbilityTarget.Resolve(found[i]);
                if (target != null && !_candidates.Contains(target))
                    _candidates.Add(target);
            }

            _candidates.Sort((left, right) =>
                (left.transform.position - center).sqrMagnitude.CompareTo(
                    (right.transform.position - center).sqrMagnitude));
        }

        private void CopyCandidatesToSelection()
        {
            _selectedTargets.Clear();
            _selectedTargets.AddRange(_candidates);
        }

        private GameObject FindCandidate(GameObject clickedTarget)
        {
            GameObject resolvedTarget = AbilityTarget.Resolve(clickedTarget);
            if (resolvedTarget == null)
                return null;

            for (int i = 0; i < _candidates.Count; i++)
            {
                if (_candidates[i] == resolvedTarget)
                    return resolvedTarget;
            }

            return null;
        }

        private void UpdateTargetingData(Vector3 fallbackPosition)
        {
            _selectedTargets.RemoveAll(target => target == null);

            GameObject primaryTarget = _selectedTargets.Count > 0
                ? _selectedTargets[0]
                : null;

            Vector3 position = primaryTarget != null
                ? primaryTarget.transform.position
                : fallbackPosition;

            Vector3 direction = Context.Caster != null
                ? position - Context.Caster.transform.position
                : Vector3.zero;

            if (direction.sqrMagnitude <= 0.000001f && Context.Caster != null)
                direction = Context.Caster.transform.forward;

            if (direction.sqrMagnitude <= 0.000001f)
                direction = Vector3.forward;

            Context.SetTargetingData(new AbilityTargetingData
            {
                Position = position,
                Direction = direction.normalized,
                Targets = new List<GameObject>(_selectedTargets)
            });
        }
    }
}

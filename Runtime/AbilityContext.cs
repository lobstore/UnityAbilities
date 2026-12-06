using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>Shared runtime data for one abilityDefinition instance.</summary>
    public sealed class AbilityContext
    {
        public AbilityDefinition AbilityDefinition { get; private set; }
        public AbilityStateMachine StateMachine { get; private set; }
        public GameObject Caster { get; private set; }
        public AbilityTargetingData TargetingData { get; private set; }

        public AbilityContext(
            AbilityDefinition abilityDefinition,
            GameObject caster,
            AbilityStateMachine stateMachine,
            AbilityTargetingData targetingData = null)
        {
            AbilityDefinition = abilityDefinition;
            Caster = caster;
            StateMachine = stateMachine;
            TargetingData = targetingData ?? new AbilityTargetingData(caster);
        }

        public void SetTargetingData(AbilityTargetingData targetingData)
        {
            TargetingData = targetingData ?? new AbilityTargetingData(Caster);
        }
    }

    /// <summary>
    /// Base class for runtime data created and updated by an AbilityTargetingStrategy.
    /// Custom strategies may derive from this type and keep their own targeting state.
    /// </summary>
    public class AbilityTargetingData
    {
        public Vector3 Position;
        public Vector3 Direction;
        public readonly List<GameObject> CandidateTargets = new List<GameObject>();
        public List<GameObject> Targets = new List<GameObject>();

        public bool IsConfirmed { get; private set; }

        public GameObject PrimaryTarget
        {
            get
            {
                if (Targets == null)
                    return null;

                for (int i = 0; i < Targets.Count; i++)
                {
                    if (Targets[i] != null)
                        return Targets[i];
                }

                return null;
            }
        }

        public AbilityTargetingData(GameObject caster = null)
        {
            Position = caster != null ? caster.transform.position : Vector3.zero;
            Direction = caster != null ? caster.transform.forward : Vector3.forward;
        }

        public void SetAim(Vector3 position, Vector3 direction)
        {
            Position = position;
            if (direction.sqrMagnitude > 0.0001f)
                Direction = direction.normalized;
        }

        public void Confirm()
        {
            IsConfirmed = true;
        }

        public void SetCandidateTargets(IEnumerable<GameObject> targets)
        {
            CandidateTargets.Clear();
            if (targets == null)
                return;

            foreach (GameObject target in targets)
            {
                if (target != null && !CandidateTargets.Contains(target))
                    CandidateTargets.Add(target);
            }
        }

        public void ClearResolvedTargets()
        {
            if (Targets != null)
                Targets.Clear();
        }

        internal void SetResolvedTargets(IEnumerable<GameObject> targets)
        {
            if (Targets == null)
                Targets = new List<GameObject>();
            else
                Targets.Clear();

            if (targets == null)
                return;

            HashSet<GameObject> unique = new HashSet<GameObject>();
            foreach (GameObject target in targets)
            {
                if (target != null && unique.Add(target))
                    Targets.Add(target);
            }
        }

        public void ClearTargets()
        {
            CandidateTargets.Clear();
            ClearResolvedTargets();
            IsConfirmed = false;
        }
    }

    [System.Serializable]
    public struct AbilityData
    {
        public string Name;
        public Sprite Icon;
        [TextArea] public string Description;
        [Min(0f)] public float Cooldown;
        public bool IsPassive;
    }
}

using Alchemy.Inspector;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [CreateAssetMenu(fileName = "_Ability", menuName = "LOGIYGames/Abilities/Ability")]
    public class AbilityDefinition : ScriptableObject
    {
        [Title("Data")]
        public AbilityData AbilityData;

        [TabGroup("Phases", nameof(Warmup))]
        [SerializeField] private AbilityWarmupFactory warmup;
        public AbilityWarmupFactory Warmup => warmup;

        [TabGroup("Phases", nameof(Targeting))]
        [SerializeField] private AbilityTargetingFactory targeting;
        public AbilityTargetingFactory Targeting => targeting;

        [TabGroup("Phases", nameof(Casting))]
        [SerializeField] private AbilityCastingFactory casting;
        public AbilityCastingFactory Casting => casting;

        [TabGroup("Phases", nameof(Release))]
        [SerializeField] private AbilityReleaseFactory release;
        public AbilityReleaseFactory Release => release;

        [TabGroup("Phases", nameof(Finalize))]
        [SerializeField] private AbilityFinalizeFactory finalize;
        public AbilityFinalizeFactory Finalize => finalize;

        public IReadOnlyList<string> Validate()
        {
            List<string> errors = new List<string>();

            if (float.IsNaN(AbilityData.Cooldown) ||
                float.IsInfinity(AbilityData.Cooldown) ||
                AbilityData.Cooldown < 0f)
            {
                errors.Add("Cooldown must be a finite, non-negative value.");
            }

            ValidateFactory(Warmup, nameof(Warmup), errors);
            ValidateFactory(Targeting, nameof(Targeting), errors);
            ValidateFactory(Casting, nameof(Casting), errors);
            ValidateFactory(Release, nameof(Release), errors);

            if (!AbilityData.IsPassive)
                ValidateFactory(Finalize, nameof(Finalize), errors);

            return errors;
        }

        public bool TryValidate(out string error)
        {
            IReadOnlyList<string> errors = Validate();
            error = errors.Count == 0 ? null : string.Join(Environment.NewLine, errors);
            return errors.Count == 0;
        }

        private static void ValidateFactory(
            AbilityStateStrategyFactory factory,
            string phaseName,
            ICollection<string> errors)
        {
            if (factory == null)
            {
                errors.Add($"Required phase '{phaseName}' is not configured.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(factory.ValidationError))
                errors.Add($"Phase '{phaseName}': {factory.ValidationError}");
        }
    }

    [Serializable]
    public struct AbilityData
    {
        public string Name;
        public Sprite Icon;
        [TextArea] public string Description;
        [Min(0f)] public float Cooldown;
        public bool IsPassive;
    }
}
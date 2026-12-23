using Alchemy.Inspector;
using System;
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

using LOGIYGames.Abilities;
using System.Collections.Generic;
using UnityEngine;

public sealed class ExampleAbilityController : MonoBehaviour
{
    [Header("Abilities")]
    [SerializeField] private AbilityDefinition abilityDefinition1;
    [SerializeField] private AbilityDefinition abilityDefinition2;
    [SerializeField] private AbilityDefinition abilityDefinition3;

    [Header("Input")]
    [SerializeField] private KeyCode activationKey1 = KeyCode.Alpha1;
    [SerializeField] private KeyCode activationKey2 = KeyCode.Alpha2;
    [SerializeField] private KeyCode activationKey3 = KeyCode.Alpha3;

    public bool IsTargeting => CurrentActiveAbility?.IsTargeting ?? false;

    private AbilityRuntime abilityRuntime1;
    private AbilityRuntime abilityRuntime2;
    private AbilityRuntime abilityRuntime3;
    private AbilityRuntime CurrentActiveAbility;

    [SerializeField] private List<AbilityDefinition> passives = new List<AbilityDefinition>();
    private readonly List<AbilityRuntime> passiveAbilities = new List<AbilityRuntime>();

    private void Awake()
    {
        abilityRuntime1 = abilityDefinition1 != null ? new AbilityRuntime(abilityDefinition1, gameObject) : null;
        abilityRuntime2 = abilityDefinition2 != null ? new AbilityRuntime(abilityDefinition2, gameObject) : null;
        abilityRuntime3 = abilityDefinition3 != null ? new AbilityRuntime(abilityDefinition3, gameObject) : null;

        if (passives == null)
            return;

        foreach (AbilityDefinition definition in passives)
        {
            if (definition != null && definition.AbilityData.IsPassive)
                passiveAbilities.Add(new AbilityRuntime(definition, gameObject));
        }
    }

    private void Update()
    {
        CurrentActiveAbility?.Update();

        foreach (AbilityRuntime passive in passiveAbilities)
        {
            if (passive.IsEnabled)
                passive.Update();
        }

        if (CurrentActiveAbility != null && CurrentActiveAbility.IsRunning)
            return;

        if (Input.GetKeyDown(activationKey1))
            TryStartAbility(abilityRuntime1);

        if (Input.GetKeyDown(activationKey2))
            TryStartAbility(abilityRuntime2);

        if (Input.GetKeyDown(activationKey3))
            TryStartAbility(abilityRuntime3);
    }

    private void TryStartAbility(AbilityRuntime runtime)
    {
        if (runtime == null)
            return;

        if (!runtime.TryStart(out string failMessage))
        {
            Debug.LogWarning(
                "Could not start ability: " + runtime.Data.Name + " - " + failMessage,
                this);
            return;
        }

        CurrentActiveAbility = runtime;
    }

    public void TryCancelCurrentAbility()
    {
        CurrentActiveAbility?.TryCancel();
    }

    public void OnAnimationEvent(string eventName)
    {
        CurrentActiveAbility?.OnAnimationEvent(eventName);
    }

    /// <summary>
    /// Allows a controller or AI to provide an already resolved target to the
    /// active ability. For pre-activation data, call AbilityRuntime.SetTargetingData.
    /// </summary>
    public void SetCurrentTargetingData(AbilityTargetingData targetingData)
    {
        CurrentActiveAbility?.SetTargetingData(targetingData);
    }
}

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
    [SerializeField] private KeyCode activationKey1= KeyCode.Alpha1;
    [SerializeField] private KeyCode activationKey2 = KeyCode.Alpha2;
    [SerializeField] private KeyCode activationKey3 = KeyCode.Alpha3;
    public bool IsTargeting => CurrentActiveAbility?.IsTargeting ?? false;
    private AbilityRuntime abilityRuntime1;
    private AbilityRuntime abilityRuntime2;
    private AbilityRuntime abilityRuntime3;
    private AbilityRuntime CurrentActiveAbility;
    [SerializeField] private List<AbilityDefinition> passives;
    private List<AbilityRuntime> passiveAbilities = new();

    private void Awake()
    {
        abilityRuntime1 = new AbilityRuntime(abilityDefinition1, gameObject);
        abilityRuntime2 = new AbilityRuntime(abilityDefinition2, gameObject);
        abilityRuntime3 = new AbilityRuntime(abilityDefinition3, gameObject);
        foreach (var item in passives)
        {
            if (item.AbilityData.IsPassive)
            {
                passiveAbilities.Add(new(item, gameObject));
            }
        }
    }

    private void Update()
    {
        CurrentActiveAbility?.Update();
        foreach (var item in passiveAbilities)
        {
            if (item.IsEnabled) 
            item.Update();
        }
        if (CurrentActiveAbility != null && CurrentActiveAbility.IsRunning)
        {
            return;
        }
        if (Input.GetKeyDown(activationKey1))
        {
            TryStartAbility(abilityRuntime1);
        }
        if (Input.GetKeyDown(activationKey2))
        {
            TryStartAbility(abilityRuntime2);
        }
        if (Input.GetKeyDown(activationKey3))
        {
            TryStartAbility(abilityRuntime3);
        }
    }

    private void TryStartAbility(AbilityRuntime runtime)
    {
        if (runtime == null) return;
        if (!runtime.TryStart(out string failMessage))
        {
            Debug.LogWarning($"Could not start ability: {runtime.Data.Name} - {failMessage}", this);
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
}
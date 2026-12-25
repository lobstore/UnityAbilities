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

    [SerializeField] private List<AbilityDefinition> passives = new List<AbilityDefinition>();

    private AbilityRuntime abilityRuntime1;
    private AbilityRuntime abilityRuntime2;
    private AbilityRuntime abilityRuntime3;
    private AbilityRuntime CurrentActiveAbility;
    private readonly List<AbilityRuntime> passiveAbilities = new List<AbilityRuntime>();

    public bool IsTargeting => CurrentActiveAbility != null && CurrentActiveAbility.IsTargeting;

    private void Awake()
    {
        abilityRuntime1 = CreateRuntime(abilityDefinition1);
        abilityRuntime2 = CreateRuntime(abilityDefinition2);
        abilityRuntime3 = CreateRuntime(abilityDefinition3);

        if (passives == null)
            return;

        foreach (var definition in passives)
        {
            if (definition != null && definition.AbilityData.IsPassive)
                passiveAbilities.Add(CreateRuntime(definition));
        }
    }

    private AbilityRuntime CreateRuntime(AbilityDefinition definition)
    {
        return definition != null ? new AbilityRuntime(definition, gameObject) : null;
    }

    private void Update()
    {
        CurrentActiveAbility?.Update();

        foreach (var passive in passiveAbilities)
        {
            if (passive.IsEnabled)
                passive.Update();
        }

        if (CurrentActiveAbility != null && CurrentActiveAbility.IsRunning)
            return;

        if (Input.GetKeyDown(activationKey1))
            TryStartAbility(abilityRuntime1);
        else if (Input.GetKeyDown(activationKey2))
            TryStartAbility(abilityRuntime2);
        else if (Input.GetKeyDown(activationKey3))
            TryStartAbility(abilityRuntime3);
    }

    private void TryStartAbility(AbilityRuntime runtime)
    {
        if (runtime == null)
            return;

        if (runtime.TryStart(out var failMessage))
        {
            CurrentActiveAbility = runtime;
            return;
        }

        Debug.LogWarning($"Could not start ability: {runtime.Data.Name} - {failMessage}", this);
    }

    public void TryCancelCurrentAbility()
    {
        CurrentActiveAbility?.Cancel();
    }

    public void OnAnimationEvent(string eventName)
    {
        CurrentActiveAbility?.OnAnimationEvent(eventName);
    }
}
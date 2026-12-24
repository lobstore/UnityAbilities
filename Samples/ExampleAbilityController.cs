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
    private AbilityRuntime _currentActiveAbility;
    private readonly List<AbilityRuntime> _passiveAbilities = new List<AbilityRuntime>();

    public bool IsTargeting => _currentActiveAbility != null && _currentActiveAbility.IsTargeting;

    private void Awake()
    {
        abilityRuntime1 = CreateRuntime(abilityDefinition1);
        abilityRuntime2 = CreateRuntime(abilityDefinition2);
        abilityRuntime3 = CreateRuntime(abilityDefinition3);

        if (passives == null)
            return;

        foreach (AbilityDefinition definition in passives)
        {
            if (definition == null || !definition.AbilityData.IsPassive)
                continue;

            AbilityRuntime runtime = CreateRuntime(definition);
            if (runtime != null)
                _passiveAbilities.Add(runtime);
        }
    }

    private void Update()
    {
        _currentActiveAbility?.Update();

        foreach (AbilityRuntime passive in _passiveAbilities)
        {
            if (passive.IsEnabled)
                passive.Update();
        }

        if (_currentActiveAbility != null && _currentActiveAbility.IsRunning)
            return;

        if (Input.GetKeyDown(activationKey1))
            TryStartAbility(abilityRuntime1);

        if (Input.GetKeyDown(activationKey2))
            TryStartAbility(abilityRuntime2);

        if (Input.GetKeyDown(activationKey3))
            TryStartAbility(abilityRuntime3);
    }

    public void TryCancelCurrentAbility()
    {
        _currentActiveAbility?.Cancel();
    }

    public void OnAnimationEvent(string eventName)
    {
        _currentActiveAbility?.OnAnimationEvent(eventName);
    }

    private AbilityRuntime CreateRuntime(AbilityDefinition definition)
    {
        if (definition == null)
            return null;

        try
        {
            return new AbilityRuntime(definition, gameObject);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception, this);
            return null;
        }
    }

    private void TryStartAbility(AbilityRuntime runtime)
    {
        if (runtime == null)
            return;

        if (!runtime.TryStart(out string failMessage))
        {
            Debug.LogWarning($"Could not start ability: {runtime.Data.Name} - {failMessage}", this);
            return;
        }

        _currentActiveAbility = runtime;
    }

    private void OnDestroy()
    {
        DisposeRuntime(abilityRuntime1);
        DisposeRuntime(abilityRuntime2);
        DisposeRuntime(abilityRuntime3);

        foreach (AbilityRuntime passive in _passiveAbilities)
            DisposeRuntime(passive);

        _passiveAbilities.Clear();
        _currentActiveAbility = null;
    }

    private void DisposeRuntime(AbilityRuntime runtime)
    {
        if (runtime == null)
            return;

        try
        {
            runtime.Dispose();
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception, this);
        }
    }
}
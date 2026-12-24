using LOGIYGames.Abilities;
using System.Collections.Generic;
using UnityEngine;

public sealed class ExampleAbilityController : MonoBehaviour
{
    [Header("Abilities")]
    [SerializeField] private AbilityDefinition abilityDefinition1;
    [SerializeField] private AbilityDefinition abilityDefinition2;
    [SerializeField] private AbilityDefinition abilityDefinition3;

    [Header("Activation Input")]
    [SerializeField] private KeyCode activationKey1 = KeyCode.Alpha1;
    [SerializeField] private KeyCode activationKey2 = KeyCode.Alpha2;
    [SerializeField] private KeyCode activationKey3 = KeyCode.Alpha3;

    [Header("Targeting Input")]
    [SerializeField] private Camera targetingCamera;
    [SerializeField] private KeyCode confirmTargetingKey = KeyCode.Mouse0;
    [SerializeField] private KeyCode cancelTargetingKey = KeyCode.Escape;

    public bool IsTargeting => CurrentActiveAbility != null && CurrentActiveAbility.IsTargeting;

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
        UpdateTargetingInput();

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

    private void UpdateTargetingInput()
    {
        AbilityRuntime ability = CurrentActiveAbility;
        if (ability == null || !ability.IsTargeting)
            return;

        Camera cameraToUse = targetingCamera != null ? targetingCamera : Camera.main;
        if (cameraToUse != null)
        {
            Ray aimRay = cameraToUse.ScreenPointToRay(Input.mousePosition);
            ability.TrySetTargetingAimRay(aimRay);
        }

        if (Input.GetKeyDown(confirmTargetingKey))
            ability.ConfirmTargeting();

        if (Input.GetKeyDown(cancelTargetingKey))
            ability.TryCancelTargeting();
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

    /// <summary>Allows a controller or AI to provide an already resolved target.</summary>
    public void SetCurrentTargetingData(AbilityTargetingData targetingData)
    {
        CurrentActiveAbility?.SetTargetingData(targetingData);
    }

    /// <summary>Allows a controller or AI to update the ray used by the active targeting strategy.</summary>
    public bool SetCurrentTargetingAimRay(Ray aimRay)
    {
        return CurrentActiveAbility != null && CurrentActiveAbility.TrySetTargetingAimRay(aimRay);
    }

    /// <summary>Allows a controller or AI to set the active selected target.</summary>
    public bool SetCurrentTargetingTarget(GameObject target)
    {
        return CurrentActiveAbility != null && CurrentActiveAbility.TrySetTargetingTarget(target);
    }

    /// <summary>Confirms the active ray or selected target.</summary>
    public bool ConfirmCurrentTargeting()
    {
        return CurrentActiveAbility != null && CurrentActiveAbility.ConfirmTargeting();
    }
}

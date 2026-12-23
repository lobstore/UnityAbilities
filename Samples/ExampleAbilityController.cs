using LOGIYGames.Abilities;
using UnityEngine;

public sealed class ExampleAbilityController : MonoBehaviour
{
    [Header("Abilities")]
    [SerializeField] private AbilityDefinition abilityDefinition;

    [Header("Input")]
    [SerializeField] private KeyCode activationKey = KeyCode.Alpha1;
    public bool IsTargeting => abilityRuntime?.IsTargeting ?? false;
    private AbilityRuntime abilityRuntime;

    private void Awake()
    {
        abilityRuntime = new AbilityRuntime(abilityDefinition, gameObject);
    }

    private void Update()
    {
        abilityRuntime?.Update();

        if (Input.GetKeyDown(activationKey))
        {
            TryStartAbility(abilityRuntime);
        }
    }

    private void TryStartAbility(AbilityRuntime runtime)
    {
        if (runtime == null)
            return;

        if (!runtime.TryStart(out string failMessage))
        {
            Debug.LogWarning(
                $"Could not start ability: {runtime.Data.Name} - {failMessage}",
                this
            );
        }
    }

    public void ForwardAnimationEvent(string eventName)
    {
        abilityRuntime?.OnAnimationEvent(eventName);
    }
}
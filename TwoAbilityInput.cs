using LOGIYGames.Abilities;
using UnityEngine;

public sealed class TwoAbilityInput : MonoBehaviour
{
    [Header("Abilities")]
    [SerializeField] private AbilityDefinition firstAbility;
    [SerializeField] private AbilityDefinition secondAbility;

    [Header("Input")]
    [SerializeField] private KeyCode activationKey = KeyCode.Q;

    private AbilityRuntime _firstRuntime;
    private AbilityRuntime _secondRuntime;

    private void Awake()
    {
        _firstRuntime = CreateRuntime(firstAbility);
        _secondRuntime = CreateRuntime(secondAbility);
    }

    private AbilityRuntime CreateRuntime(AbilityDefinition definition)
    {
        if (definition == null)
        {
            Debug.LogError("Ability Definition is missing!", this);
            return null;
        }

        if (!definition.IsConfigurationValid(out string error))
        {
            Debug.LogError(
                $"Invalid ability '{definition.AbilityData.Name}': {error}",
                definition
            );
            return null;
        }

        var runtime = new AbilityRuntime(definition, gameObject);
        runtime.SetEnabled(true);

        return runtime;
    }

    private void Update()
    {
        // Обновление обеих абилок.
        _firstRuntime?.Update();
        _secondRuntime?.Update();

        // Запуск по нажатию выбранной клавиши.
        if (Input.GetKeyDown(activationKey))
        {
            ActivateAbilities();
        }
    }

    private void ActivateAbilities()
    {
        TryStartAbility(_firstRuntime, firstAbility);
        TryStartAbility(_secondRuntime, secondAbility);
    }

    private void TryStartAbility(
        AbilityRuntime runtime,
        AbilityDefinition definition)
    {
        if (runtime == null)
            return;

        if (!runtime.TryStart())
        {
            Debug.LogWarning(
                $"Could not start ability: {definition.AbilityData.Name}",
                this
            );
        }
    }

    // Передача Animation Events обеим абилкам.
    public void ForwardAnimationEvent(string eventName)
    {
        _firstRuntime?.OnAnimationEvent(eventName);
        _secondRuntime?.OnAnimationEvent(eventName);
    }
}
using Alchemy.Inspector;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public class AbilityObjectSpawnData
    {
        [AssetsOnly] public GameObject prefab;
        public AOInitializationType initializationType;
        [ShowIf(nameof(IsInitializationByTime))] [Min(0f)] public float time;
        [ShowIf(nameof(IsInitializationByAnimation))] public string animationEventName;

        public enum AOInitializationType
        {
            Instant,
            Time,
            Animation,
            StateExit
        }

        public string GetValidationError()
        {
            if (prefab == null)
                return "An ability object prefab is required.";

            switch (initializationType)
            {
                case AOInitializationType.Instant:
                case AOInitializationType.StateExit:
                    return null;

                case AOInitializationType.Time:
                    return float.IsNaN(time) || float.IsInfinity(time) || time < 0f
                        ? "Initialization time must be finite and non-negative."
                        : null;

                case AOInitializationType.Animation:
                    return string.IsNullOrWhiteSpace(animationEventName)
                        ? "An initialization animation event name is required."
                        : null;

                default:
                    return "Initialization type is invalid.";
            }
        }

        private bool IsInitializationByAnimation => initializationType == AOInitializationType.Animation;
        private bool IsInitializationByTime => initializationType == AOInitializationType.Time;
    }

    [Serializable]
    public class AbilityObjectSpawnModuleDefinition : ModuleDefinition
    {
        [SerializeField] private AbilityObjectSpawnModuleData data;

        public override string ValidationError
        {
            get
            {
                if (data == null)
                    return "Ability object spawn module data is not configured.";

                string moduleError = data.GetValidationError();
                if (!string.IsNullOrEmpty(moduleError))
                    return moduleError;

                if (data.SpawnData == null)
                    return "Spawn transform/lifetime data is not configured.";
                if (data.abilityObjectData == null)
                    return "Ability object initialization data is not configured.";

                return data.SpawnData.GetValidationError() ??
                       data.abilityObjectData.GetValidationError();
            }
        }

        public override ModuleRuntime Create(AbilityContext context)
        {
            if (!string.IsNullOrEmpty(ValidationError))
                throw new InvalidOperationException(ValidationError);

            return new SpawnAbilityObjectRuntime(context, data);
        }
    }

    [Serializable]
    public class AbilityObjectSpawnModuleData : SpawnModuleData
    {
        public AbilityObjectSpawnData abilityObjectData = new AbilityObjectSpawnData();
    }

    public sealed class SpawnAbilityObjectRuntime : SpawnGOModuleRuntime
    {
        private sealed class PendingInitialization
        {
            public AbilityObject AbilityObject;
            public float SpawnTime;
        }

        private readonly AbilityObjectSpawnData _data;
        private readonly List<PendingInitialization> _pending = new List<PendingInitialization>();
        private bool _initializationAnimationReceived;

        public SpawnAbilityObjectRuntime(AbilityContext context, AbilityObjectSpawnModuleData spawnData)
            : base(context, spawnData)
        {
            _data = spawnData.abilityObjectData
                ?? throw new ArgumentException("Ability object spawn data is required.", nameof(spawnData));
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            return UnityEngine.Object.Instantiate(_data.prefab, point.Position, point.Rotation);
        }

        protected override void OnSpawned(GameObject instance, SpawnPoint point)
        {
            AbilityObject abilityObject = instance.GetComponent<AbilityObject>();
            if (abilityObject == null)
                throw new InvalidOperationException(
                    $"Ability object prefab '{instance.name}' must contain an AbilityObject component.");

            PendingInitialization pending = new PendingInitialization
            {
                AbilityObject = abilityObject,
                SpawnTime = Timer.CurrentTime
            };

            _pending.Add(pending);

            switch (_data.initializationType)
            {
                case AbilityObjectSpawnData.AOInitializationType.Instant:
                    Initialize(pending);
                    break;

                case AbilityObjectSpawnData.AOInitializationType.Time:
                    InitializeIfTimeElapsed(pending);
                    break;

                case AbilityObjectSpawnData.AOInitializationType.Animation:
                    if (_initializationAnimationReceived)
                        Initialize(pending);
                    break;

                case AbilityObjectSpawnData.AOInitializationType.StateExit:
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public override void Update()
        {
            base.Update();

            if (_data.initializationType != AbilityObjectSpawnData.AOInitializationType.Time)
                return;

            for (int i = _pending.Count - 1; i >= 0; i--)
                InitializeIfTimeElapsed(_pending[i]);
        }

        public override void OnAnimationEvent(string eventName)
        {
            base.OnAnimationEvent(eventName);

            if (_data.initializationType != AbilityObjectSpawnData.AOInitializationType.Animation ||
                !string.Equals(eventName, _data.animationEventName, StringComparison.Ordinal))
            {
                return;
            }

            _initializationAnimationReceived = true;
            InitializeAllPending();
        }

        protected override void BeforeStateExitObjectsDestroyed()
        {
            if (_data.initializationType == AbilityObjectSpawnData.AOInitializationType.StateExit)
                InitializeAllPending();
        }

        private void InitializeIfTimeElapsed(PendingInitialization pending)
        {
            if (Timer.CurrentTime - pending.SpawnTime >= _data.time)
                Initialize(pending);
        }

        private void InitializeAllPending()
        {
            for (int i = _pending.Count - 1; i >= 0; i--)
                Initialize(_pending[i]);
        }

        private void Initialize(PendingInitialization pending)
        {
            if (pending == null || pending.AbilityObject == null)
            {
                _pending.Remove(pending);
                return;
            }

            AbilityObject abilityObject = pending.AbilityObject;
            _pending.Remove(pending);

            try
            {
                abilityObject.Initialize(Context);
            }
            catch
            {
                if (abilityObject != null)
                    UnityEngine.Object.Destroy(abilityObject.gameObject);
                throw;
            }
        }
    }
}
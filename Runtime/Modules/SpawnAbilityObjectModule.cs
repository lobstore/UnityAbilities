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
        [ShowIf(nameof(IsInitializationByTime))] public float time;
        [ShowIf(nameof(IsInitializationByAnimation))] public string animationEventName;

        public enum AOInitializationType
        {
            Instant,
            Time,
            Animation,
            StateExit
        }

        private bool IsInitializationByAnimation => initializationType == AOInitializationType.Animation;
        private bool IsInitializationByTime => initializationType == AOInitializationType.Time;
    }

    [Serializable]
    public class AbilityObjectSpawnModuleDefinition : ModuleDefinition
    {
        [SerializeField] private AbilityObjectSpawnModuleData data = new AbilityObjectSpawnModuleData();

        public override ModuleRuntime Create(AbilityContext context)
        {
            return new SpawnAbilityObjectRuntime(
                context,
                data ?? new AbilityObjectSpawnModuleData());
        }
    }

    [Serializable]
    public class AbilityObjectSpawnModuleData : SpawnModuleData
    {
        public AbilityObjectSpawnData abilityObjectData = new AbilityObjectSpawnData();
    }

    public sealed class SpawnAbilityObjectRuntime : SpawnGOModuleRuntime
    {
        private sealed class SpawnedAbilityObject
        {
            public AbilityObject Instance;
            public bool Initialized;

            public SpawnedAbilityObject(AbilityObject instance)
            {
                Instance = instance;
            }
        }

        private readonly AbilityObjectSpawnData _data;
        private readonly List<SpawnedAbilityObject> _spawnedObjects =
            new List<SpawnedAbilityObject>();

        public SpawnAbilityObjectRuntime(
            AbilityContext context,
            AbilityObjectSpawnModuleData spawnData)
            : base(context, spawnData)
        {
            _data = spawnData?.abilityObjectData ?? new AbilityObjectSpawnData
            {
                initializationType = AbilityObjectSpawnData.AOInitializationType.Instant
            };
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            if (_data.prefab == null)
                throw new InvalidOperationException("AbilityObject spawn module has no prefab.");

            return UnityEngine.Object.Instantiate(_data.prefab, point.Position, point.Rotation);
        }

        protected override void OnSpawned(GameObject instanceGO, SpawnPoint point)
        {
            AbilityObject abilityObject = instanceGO.GetComponent<AbilityObject>();
            if (abilityObject == null)
            {
                throw new InvalidOperationException(
                    "Spawned prefab " + instanceGO.name + " does not contain an AbilityObject component.");
            }

            SpawnedAbilityObject record = new SpawnedAbilityObject(abilityObject);

            switch (_data.initializationType)
            {
                case AbilityObjectSpawnData.AOInitializationType.Instant:
                    Initialize(record);
                    break;

                case AbilityObjectSpawnData.AOInitializationType.Time:
                    abilityObject.InitializeAfterDelay(Mathf.Max(0f, _data.time), Context);
                    record.Initialized = true;
                    break;

                case AbilityObjectSpawnData.AOInitializationType.Animation:
                case AbilityObjectSpawnData.AOInitializationType.StateExit:
                    _spawnedObjects.Add(record);
                    break;
            }
        }

        public override void Exit()
        {
            try
            {
                base.Exit();
            }
            finally
            {
                _spawnedObjects.Clear();
            }
        }

        public override void OnAnimationEvent(string eventName)
        {
            base.OnAnimationEvent(eventName);

            if (_data.initializationType == AbilityObjectSpawnData.AOInitializationType.Animation &&
                !string.IsNullOrEmpty(_data.animationEventName) &&
                eventName == _data.animationEventName)
            {
                InitializePending();
            }
        }

        protected override void BeforeDestroyStateExitObjects()
        {
            if (_data.initializationType == AbilityObjectSpawnData.AOInitializationType.StateExit)
                InitializePending();
        }

        private void InitializePending()
        {
            for (int i = 0; i < _spawnedObjects.Count; i++)
                Initialize(_spawnedObjects[i]);
        }

        private void Initialize(SpawnedAbilityObject record)
        {
            if (record == null || record.Initialized || record.Instance == null)
                return;

            record.Instance.Initialize(Context);
            record.Initialized = record.Instance.IsInitialized;
        }
    }
}

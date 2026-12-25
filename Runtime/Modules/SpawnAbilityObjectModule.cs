using Alchemy.Inspector;
using System;
using LOGIYGames.Timers;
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
        [SerializeField] private AbilityObjectSpawnModuleData data;

        public override ModuleRuntime Create(AbilityContext context)
        {
            return new SpawnAbilityObjectRuntime(context, data);
        }
    }

    [Serializable]
    public class AbilityObjectSpawnModuleData : SpawnModuleData
    {
        public AbilityObjectSpawnData abilityObjectData;
    }

    public sealed class SpawnAbilityObjectRuntime : SpawnGOModuleRuntime
    {
        private readonly AbilityObjectSpawnData _data;
        private readonly StopwatchTimer _initializationTimer = new StopwatchTimer();
        private AbilityObject _instance;
        private bool _initialized;

        public SpawnAbilityObjectRuntime(AbilityContext context, AbilityObjectSpawnModuleData spawnData)
            : base(context, spawnData)
        {
            _data = spawnData?.abilityObjectData ?? new AbilityObjectSpawnData();
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            return _data.prefab != null
                ? UnityEngine.Object.Instantiate(_data.prefab, point.Position, point.Rotation)
                : null;
        }

        protected override void OnSpawned(GameObject instance, SpawnPoint point)
        {
            base.OnSpawned(instance, point);
            _instance = instance.GetComponent<AbilityObject>();
            _initializationTimer.Start();

            if (_data.initializationType == AbilityObjectSpawnData.AOInitializationType.Instant)
                InitializeAbilityObject();
        }

        public override void Update()
        {
            base.Update();

            if (!_initialized &&
                _data.initializationType == AbilityObjectSpawnData.AOInitializationType.Time &&
                _instance != null &&
                _initializationTimer.CurrentTime >= Mathf.Max(0f, _data.time))
            {
                InitializeAbilityObject();
            }
        }

        public override void OnAnimationEvent(string eventName)
        {
            base.OnAnimationEvent(eventName);

            if (!_initialized &&
                _data.initializationType == AbilityObjectSpawnData.AOInitializationType.Animation &&
                eventName == _data.animationEventName)
            {
                InitializeAbilityObject();
            }
        }

        public override void Exit()
        {
            base.Exit();

            if (_data.initializationType == AbilityObjectSpawnData.AOInitializationType.StateExit)
                InitializeAbilityObject();

            _initializationTimer.Stop();
        }

        private void InitializeAbilityObject()
        {
            if (_initialized)
                return;

            _initialized = true;
            _initializationTimer.Stop();
            if (_instance != null)
                _instance.Initialize(Context);
        }
    }
}
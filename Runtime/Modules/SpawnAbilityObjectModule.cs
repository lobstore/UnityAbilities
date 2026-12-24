using Alchemy.Inspector;
using Den.Tools;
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
        [SerializeField] AbilityObjectSpawnModuleData data;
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
        AbilityObjectSpawnData _data;
        List<AbilityObject> instances = new();
        private bool initialized;

        public SpawnAbilityObjectRuntime(AbilityContext context, AbilityObjectSpawnModuleData spawnData) : base(context, spawnData)
        {
            _data = spawnData.abilityObjectData;
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            if (_data.prefab == null)
                return null;

            return UnityEngine.Object.Instantiate(_data.prefab, point.Position, point.Rotation);
        }
        protected override void OnSpawned(GameObject instanceGO, SpawnPoint point)
        {
            base.OnSpawned(instanceGO, point);
            instances.Add( instanceGO.GetComponent<AbilityObject>());
            switch (_data.initializationType)
            {
                case AbilityObjectSpawnData.AOInitializationType.Instant:
                    if (!initialized)
                    {
                        foreach (var item in instances)
                        {
                            item?.Initialize(Context);
                        }
                        initialized = true;
                    }
                    break;
                default:
                    break;
            }

        }
        public override void Update()
        {
            base.Update();
            if (_data.initializationType == AbilityObjectSpawnData.AOInitializationType.Time && !initialized)
            {
                if (Timer.CurrentTime >= _data.time)
                {
                    foreach (var item in instances)
                    {
                        item?.Initialize(Context);
                    }
                    initialized = true;
                }
            }
        }
        public override void OnAnimationEvent(string eventName)
        {
            base.OnAnimationEvent(eventName);
            if(_data.initializationType == AbilityObjectSpawnData.AOInitializationType.Animation && eventName == _data.animationEventName && !initialized)
            {
                foreach (var item in instances)
                {
                    item?.Initialize(Context);
                }
                initialized = true;
            }
        }
        public override void Exit()
        {
            base.Exit();
            if (_data.initializationType == AbilityObjectSpawnData.AOInitializationType.StateExit && !initialized)
            {
                foreach (var item in instances)
                {
                    item?.Initialize(Context);
                }
                initialized = true;
            }
        }
    }
}
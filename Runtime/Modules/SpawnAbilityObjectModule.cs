using Alchemy.Inspector;
using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityObjectSpawnData
    {
        [AssetsOnly] public GameObject prefab;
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
        protected override void OnSpawned(GameObject instance, SpawnPoint point)
        {
            base.OnSpawned(instance, point);
            instance.GetComponent<AbilityObject>()?.Initialize(Context);
        }
    }
}
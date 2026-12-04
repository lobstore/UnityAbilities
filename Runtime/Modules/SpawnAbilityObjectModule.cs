using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilityObjectSpawnData
    {
        public GameObject prefab;
    }
    [Serializable]
    public class AbilityObjectSpawnModuleDefinition : AbilityModuleDefinition
    {
        [SerializeField] AbilityObjectSpawnModuleData data;
        public override AbilityModuleRuntime Create(AbilityContext context)
        {
            return new SpawnAbilityObjectRuntime(context, data);
        }
    }
    [Serializable]
    public class AbilityObjectSpawnModuleData : AbilitySpawnModuleData
    {
        public AbilityObjectSpawnData abilityObjectData;
    }
    public sealed class SpawnAbilityObjectRuntime : SpawnGOAbilityModuleRuntime
    {
        AbilityObjectSpawnData _data;
        public SpawnAbilityObjectRuntime(AbilityContext context, AbilityObjectSpawnModuleData spawnData) : base(context, spawnData)
        {
            _data = spawnData.abilityObjectData;
            if (_data.prefab.GetComponent<AbilityObject>() == null)
            {
                Debug.Log("AbilityObject Prefab doesnt have AbilityObject Script");
            }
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
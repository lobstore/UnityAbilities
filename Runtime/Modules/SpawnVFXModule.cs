using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct VFXData
    {
        public GameObject prefab;
    }
    [Serializable]
    public class AbilityStateStrategyVFXSpawnModuleData : AbilityStateStrategySpawnModuleData
    {
        public VFXData vfxData;
    }
    [Serializable]
    public sealed class SpawnVFXModuleDefinition : AbilityStateStrategyModuleDefinition
    {
        [SerializeField]
        private AbilityStateStrategyVFXSpawnModuleData Data;

        public override AbilityStateStrategyModuleRuntime Create(AbilityContext context)
        {
            return new SpawnVFXModuleRuntime(context, Data);
        }
    }

    public sealed class SpawnVFXModuleRuntime : AbilitySpawnStateStrategyModuleRuntime
    {
        VFXData _data;

        public SpawnVFXModuleRuntime(AbilityContext context, AbilityStateStrategyVFXSpawnModuleData spawnData) : base(context, spawnData)
        {
            _data = spawnData.vfxData;
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            if (_data.prefab == null)
                return null;

            return UnityEngine.Object.Instantiate(_data.prefab, point.Position, point.Rotation);
        }
    }
}

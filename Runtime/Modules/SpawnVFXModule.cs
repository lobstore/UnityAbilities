using Alchemy.Inspector;
using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct VFXData
    {
       [AssetsOnly] public GameObject prefab;
    }
    [Serializable]
    public class SpawnVFXModuleData : SpawnModuleData
    {
        public VFXData vfxData;
    }
    [Serializable]
    public sealed class SpawnVFXModuleDefinition : ModuleDefinition
    {
        [SerializeField]
        private SpawnVFXModuleData Data;

        public override ModuleRuntime Create(AbilityContext context)
        {
            return new SpawnVFXModuleRuntime(context, Data);
        }
    }
    public sealed class SpawnVFXModuleRuntime : SpawnGOModuleRuntime
    {
        VFXData _data;

        public SpawnVFXModuleRuntime(AbilityContext context, SpawnVFXModuleData spawnData) : base(context, spawnData)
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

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
        [SerializeField] private SpawnVFXModuleData Data = new SpawnVFXModuleData();

        public override ModuleRuntime Create(AbilityContext context)
        {
            return new SpawnVFXModuleRuntime(
                context,
                Data ?? new SpawnVFXModuleData());
        }
    }

    public sealed class SpawnVFXModuleRuntime : SpawnGOModuleRuntime
    {
        private readonly VFXData _data;

        public SpawnVFXModuleRuntime(AbilityContext context, SpawnVFXModuleData spawnData)
            : base(context, spawnData)
        {
            _data = spawnData != null ? spawnData.vfxData : new VFXData();
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            if (_data.prefab == null)
                return null;

            return UnityEngine.Object.Instantiate(_data.prefab, point.Position, point.Rotation);
        }
    }
}

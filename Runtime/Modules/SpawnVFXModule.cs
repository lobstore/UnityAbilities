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
        [SerializeField] private SpawnVFXModuleData Data;

        public override string ValidationError
        {
            get
            {
                if (Data == null)
                    return "VFX module data is not configured.";

                string moduleError = Data.GetValidationError();
                if (!string.IsNullOrEmpty(moduleError))
                    return moduleError;

                if (Data.SpawnData == null)
                    return "Spawn transform/lifetime data is not configured.";

                return Data.SpawnData.GetValidationError() ??
                       (Data.vfxData.prefab == null ? "VFX prefab is required." : null);
            }
        }

        public override ModuleRuntime Create(AbilityContext context)
        {
            if (!string.IsNullOrEmpty(ValidationError))
                throw new InvalidOperationException(ValidationError);

            return new SpawnVFXModuleRuntime(context, Data);
        }
    }

    public sealed class SpawnVFXModuleRuntime : SpawnGOModuleRuntime
    {
        private readonly VFXData _data;

        public SpawnVFXModuleRuntime(AbilityContext context, SpawnVFXModuleData spawnData)
            : base(context, spawnData)
        {
            _data = spawnData.vfxData;
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            return UnityEngine.Object.Instantiate(_data.prefab, point.Position, point.Rotation);
        }
    }
}
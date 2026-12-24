using Alchemy.Inspector;
using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public class SpawnData
    {
        public SpawnPointType SpawnPoint;
        [ShowIf(nameof(IsTargetSpawn))] public SpawnTargetMode TargetMode;
        [HideIf(nameof(IsTargetSpawn))] public SpawnRotationMode RotationMode;

        [Tooltip("Parent the spawned object to the selected spawn transform. For Position, the caster transform is used as the parent when available.")]
        [ShowIf(nameof(HasTransformSpawn))] public bool ParentToSpawnPoint;

        [Tooltip("Position offset in the local space of the spawn point (or in the spawn rotation when not parented).")]
        [TabGroup("Transform", "Position")]
        public Vector3 LocalPositionOffset;

        [Tooltip("Euler rotation offset in the local space of the spawn point.")]
        [TabGroup("Transform", "Rotation")]
        public Vector3 LocalRotationOffset;

        [Tooltip("Scale applied to the spawned object.")]
        [TabGroup("Transform", "Scale")]
        public Vector3 Scale;

        public SpawnLifetimeType LifetimeType;

        [Min(0f)]
        [Tooltip("Used only when Lifetime Type is Detached. A value of zero destroys the object at the end of the current frame.")]
        [ShowIf(nameof(IsDetachedLifetime))] public float Lifetime;

        public enum SpawnPointType
        {
            Caster,
            Position,
            Target
        }

        public enum SpawnTargetMode
        {
            FirstTarget,
            AllTargets
        }

        public enum SpawnLifetimeType
        {
            Detached,
            State
        }

        public enum SpawnRotationMode
        {
            CasterForward,
            ToPosition,
            TargetNormal
        }

        private bool IsTargetSpawn() => SpawnPoint == SpawnPointType.Target;
        private bool IsDetachedLifetime() => LifetimeType == SpawnLifetimeType.Detached;
        private bool HasTransformSpawn() => SpawnPoint == SpawnPointType.Caster || SpawnPoint == SpawnPointType.Target;
    }

    [Serializable]
    public class SpawnModuleData : ModuleData
    {
        public SpawnData SpawnData = new SpawnData
        {
            Scale = Vector3.one,
            Lifetime = 2f
        };
    }
}

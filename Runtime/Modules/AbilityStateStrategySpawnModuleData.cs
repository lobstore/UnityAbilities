using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AbilitySpawnData
    {
        public AbilitySpawnPointType SpawnPoint;
        public AbilitySpawnTargetMode TargetMode;

        [Tooltip("Parent the spawned object to the selected spawn transform. For Position, the caster transform is used as the parent when available.")]
        public bool ParentToSpawnPoint;

        [Tooltip("Position offset in the local space of the spawn point (or in the spawn rotation when not parented).")]
        public Vector3 LocalPositionOffset;

        [Tooltip("Euler rotation offset in the local space of the spawn point.")]
        public Vector3 LocalRotationOffset;

        [Tooltip("Scale applied to the spawned object.")]
        public Vector3 Scale;

        public AbilitySpawnLifetimeType LifetimeType;

        [Min(0f)]
        [Tooltip("Used only when Lifetime Type is Detached. A value of zero destroys the object at the end of the current frame.")]
        public float Lifetime;

        public enum AbilitySpawnPointType
        {
            Position,
            Target,
            Caster
        }

        public enum AbilitySpawnTargetMode
        {
            FirstTarget,
            AllTargets
        }

        public enum AbilitySpawnLifetimeType
        {
            Detached,
            StateExit
        }
    }
    /// <summary>Shared spawn settings used by VFX and SFX modules.</summary>
    [Serializable]
    public class AbilityStateStrategySpawnModuleData : AbilityStateStrategyModuleData
    {
        public AbilitySpawnData SpawnData = new AbilitySpawnData()
        {
            Scale = Vector3.one,
            Lifetime = 2f
        };
    }
}

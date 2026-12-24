using Alchemy.Inspector;
using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public class SpawnData
    {
        public SpawnPointType SpawnPoint;
        public SpawnRotationMode RotationMode;

        [Tooltip("Parent the spawned object to the caster transform. For Position, target coordinates are used while the caster remains the parent.")]
        public bool ParentToSpawnPoint;

        [TabGroup("Transform", "Position")]
        public Vector3 LocalPositionOffset;

        [TabGroup("Transform", "Rotation")]
        public Vector3 LocalRotationOffset;

        [TabGroup("Transform", "Scale")]
        public Vector3 Scale = Vector3.one;

        public SpawnLifetimeType LifetimeType;

        [Min(0f)]
        [Tooltip("Used only when Lifetime Type is Detached. A value of zero destroys the object at the end of the current frame.")]
        [ShowIf(nameof(IsDetachedLifetime))] public float Lifetime = 2f;

        public enum SpawnPointType
        {
            Caster,
            Position
        }

        public enum SpawnLifetimeType
        {
            Detached,
            State
        }

        public enum SpawnRotationMode
        {
            CasterForward,
            ToPosition
        }

        public string GetValidationError()
        {
            if (!Enum.IsDefined(typeof(SpawnPointType), SpawnPoint) ||
                !Enum.IsDefined(typeof(SpawnLifetimeType), LifetimeType) ||
                !Enum.IsDefined(typeof(SpawnRotationMode), RotationMode))
            {
                return "Spawn configuration contains an invalid enum value.";
            }

            if (float.IsNaN(Lifetime) || float.IsInfinity(Lifetime) || Lifetime < 0f)
                return "Spawn lifetime must be finite and non-negative.";

            if (!IsFinite(LocalPositionOffset) || !IsFinite(LocalRotationOffset) || !IsFinite(Scale))
                return "Spawn transform values must be finite.";

            return null;
        }

        private static bool IsFinite(Vector3 value)
        {
            return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private bool IsDetachedLifetime() => LifetimeType == SpawnLifetimeType.Detached;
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
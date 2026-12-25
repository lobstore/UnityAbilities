using UnityEngine;

namespace LOGIYGames.Abilities
{
    public struct SpawnPoint
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public Transform Transform;

        public SpawnPoint(Vector3 position, Quaternion rotation, Transform transform)
        {
            Position = position;
            Rotation = rotation;
            Transform = transform;
        }
    }

    public abstract class SpawnGOModuleRuntime : ModuleRuntime
    {
        private readonly SpawnData _spawnData;
        private GameObject _spawnedObject;

        protected SpawnGOModuleRuntime(AbilityContext context, SpawnModuleData spawnData)
            : base(context, spawnData)
        {
            _spawnData = spawnData.SpawnData ?? new SpawnData { Scale = Vector3.one };
        }

        protected sealed override void Execute()
        {
            var point = ResolveSpawnPoint();
            var instance = CreateSpawnedObject(point);
            if (instance == null)
                return;

            _spawnedObject = instance;
            ApplySpawnTransform(instance.transform, point);
            OnSpawned(instance, point);

            if (_spawnData.LifetimeType == SpawnData.SpawnLifetimeType.Detached)
                Object.Destroy(instance, Mathf.Max(0f, _spawnData.Lifetime));
        }

        protected abstract GameObject CreateSpawnedObject(SpawnPoint point);
        protected virtual void OnSpawned(GameObject instance, SpawnPoint point) { }

        public override void Exit()
        {
            base.Exit();

            if (_spawnData.LifetimeType != SpawnData.SpawnLifetimeType.State || _spawnedObject == null)
                return;

            Object.Destroy(_spawnedObject);
            _spawnedObject = null;
        }

        private SpawnPoint ResolveSpawnPoint()
        {
            var caster = Context.Caster.transform;
            var targeting = Context.TargetingData;

            switch (_spawnData.SpawnPoint)
            {
                case SpawnData.SpawnPointType.Position:
                    return new SpawnPoint(
                        targeting != null ? targeting.Position : caster.position,
                        GetSpawnRotation(caster),
                        caster);

                case SpawnData.SpawnPointType.Caster:
                default:
                    return new SpawnPoint(caster.position, GetSpawnRotation(caster), caster);
            }
        }

        private Quaternion GetSpawnRotation(Transform caster)
        {
            switch (_spawnData.RotationMode)
            {
                case SpawnData.SpawnRotationMode.ToPosition:
                    if (Context.TargetingData == null)
                        return caster.rotation;

                    var direction = Context.TargetingData.Position - caster.position;
                    return direction.sqrMagnitude > 0.0001f
                        ? Quaternion.LookRotation(direction)
                        : caster.rotation;

                case SpawnData.SpawnRotationMode.CasterForward:
                default:
                    return caster.rotation;
            }
        }

        private void ApplySpawnTransform(Transform spawned, SpawnPoint point)
        {
            var parent = _spawnData.ParentToSpawnPoint ? point.Transform : null;
            if (parent != null)
                spawned.SetParent(parent, true);

            spawned.SetPositionAndRotation(point.Position, point.Rotation);

            if (parent != null)
            {
                spawned.localPosition += _spawnData.LocalPositionOffset;
                spawned.localRotation *= Quaternion.Euler(_spawnData.LocalRotationOffset);
            }
            else
            {
                spawned.position += point.Rotation * _spawnData.LocalPositionOffset;
                spawned.rotation *= Quaternion.Euler(_spawnData.LocalRotationOffset);
            }

            spawned.localScale = _spawnData.Scale;
        }
    }
}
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
        private GameObject instcneGO;

        protected SpawnGOModuleRuntime(AbilityContext context, SpawnModuleData spawnData) : base(context, spawnData)
        {
            _spawnData = spawnData.SpawnData;
        }

        protected sealed override void Execute()
        {
            SpawnPoint point = ResolveSpawnPoint();
            instcneGO = CreateSpawnedObject(point);
            if (instcneGO == null) return;

            ApplySpawnTransform(instcneGO.transform, point);
            OnSpawned(instcneGO, point);
            if (_spawnData.LifetimeType == SpawnData.SpawnLifetimeType.Detached)
            {
                Object.Destroy(instcneGO, Mathf.Max(0f, _spawnData.Lifetime));
            }
        }

        protected abstract GameObject CreateSpawnedObject(SpawnPoint point);

        protected virtual void OnSpawned(GameObject instance, SpawnPoint point) { }

        public override void Exit()
        {
            base.Exit();
            if (_spawnData.LifetimeType == SpawnData.SpawnLifetimeType.State)
            {
                if (instcneGO != null)
                {
                    Object.Destroy(instcneGO);
                    instcneGO = null;
                }
            }
        }

        private SpawnPoint ResolveSpawnPoint()
        {
            SpawnPoint result = new();

            switch (_spawnData.SpawnPoint)
            {
                case SpawnData.SpawnPointType.Position:
                    {

                        Vector3 position = Context.Caster.transform.position;
                        Quaternion rotation = GetSpawnRotation();
                        Transform transform = null;
                        if (Context.TargetingData == null)
                        {
                            Debug.LogError("Context.TargetingData = null, Spawn Position fallback to caster position");
                        }
                        else
                        {
                            position = Context.TargetingData.Position;
                        }

                        result = new SpawnPoint(position, rotation, transform);
                        break;
                    }

                case SpawnData.SpawnPointType.Caster:
                    {
                        Vector3 position = Context.Caster.transform.position;
                        Transform transform = Context.Caster.transform;
                        Quaternion rotation = GetSpawnRotation();

                        result = new SpawnPoint(
                                position,
                                rotation,
                                transform);
                        break;
                    }
            }

            return result;
        }

        private Quaternion GetSpawnRotation()
        {
            Quaternion rotation = Context.Caster.transform.rotation;
            switch (_spawnData.RotationMode)
            {
                case SpawnData.SpawnRotationMode.CasterForward:
                    rotation = Quaternion.LookRotation(Context.Caster.transform.forward);
                    break;
                case SpawnData.SpawnRotationMode.ToPosition:
                    if (Context.TargetingData == null)
                    {
                        Debug.LogError("AbilityContext.TargetingData = null, Spawn Rotation fallback to caster rotation");
                        return rotation;
                    }
                    Vector3 direction = Context.TargetingData.Position - Context.Caster.transform.position;
                    if (direction.sqrMagnitude > 0f)
                        rotation = Quaternion.LookRotation(direction.normalized);
                    break;
                default:
                    break;
            }

            return rotation;
        }


        private void ApplySpawnTransform(Transform spawnedTransform, SpawnPoint point)
        {
            Transform parent = null;
            if (_spawnData.ParentToSpawnPoint && point.Transform != null)
                parent = point.Transform;

            if (parent != null)
                spawnedTransform.SetParent(parent, true);

            spawnedTransform.position = point.Position;
            spawnedTransform.rotation = point.Rotation;

            if (parent != null)
            {
                spawnedTransform.localPosition += _spawnData.LocalPositionOffset;
                spawnedTransform.localRotation = spawnedTransform.localRotation * Quaternion.Euler(_spawnData.LocalRotationOffset);
            }
            else
            {
                spawnedTransform.position += point.Rotation * _spawnData.LocalPositionOffset;
                spawnedTransform.rotation = point.Rotation * Quaternion.Euler(_spawnData.LocalRotationOffset);
            }

            spawnedTransform.localScale = _spawnData.Scale;
        }

    }
}

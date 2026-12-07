using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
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
        private readonly List<GameObject> _stateExitObjects = new List<GameObject>();

        protected SpawnGOModuleRuntime(AbilityContext context, SpawnModuleData spawnData) : base(context, spawnData)
        {
            _spawnData = spawnData.SpawnData;
        }

        protected sealed override void Execute()
        {
            List<SpawnPoint> points = ResolveSpawnPoints();
            for (int i = 0; i < points.Count; i++)
            {
                SpawnPoint point = points[i];
                GameObject instance = CreateSpawnedObject(point);
                if (instance == null)
                    continue;

                ApplySpawnTransform(instance.transform, point);
                OnSpawned(instance, point);
                RegisterLifetime(instance);
            }
        }

        protected abstract GameObject CreateSpawnedObject(SpawnPoint point);

        protected virtual void OnSpawned(GameObject instance, SpawnPoint point) { }

        public override void Exit()
        {
            base.Exit();
            DestroyStateExitObjects();
        }

        private List<SpawnPoint> ResolveSpawnPoints()
        {
            List<SpawnPoint> result = new List<SpawnPoint>();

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

                        result.Add(new SpawnPoint(position, rotation, transform));
                        break;
                    }

                case SpawnData.SpawnPointType.Caster:
                    {
                        Vector3 position = Context.Caster.transform.position;
                        Transform transform = Context.Caster.transform;
                        Quaternion rotation = GetSpawnRotation();

                        result.Add(new SpawnPoint(
                                position,
                                rotation,
                                transform));
                        break;
                    }
                case SpawnData.SpawnPointType.Target:
                    {
                        if (Context.TargetingData == null)
                        {
                            Debug.LogWarning("Targets not found, Object cannot be spawned");
                            break;
                        }
                        if (Context.TargetingData.Targets == null )
                        {
                            Debug.LogWarning("Targets not found, Object cannot be spawned");
                            break;
                        }
                        if (Context.TargetingData.Targets.Count == 0)
                        {
                            Debug.LogWarning("Targets not found, Object cannot be spawned");
                            break;
                        }

                        if (_spawnData.TargetMode == SpawnData.SpawnTargetMode.FirstTarget)
                        {
                            AddTargetPoint(result, Context.TargetingData.Targets[0]);
                        }
                        else
                        {
                            for (int i = 0; i < Context.TargetingData.Targets.Count; i++)
                                AddTargetPoint(result, Context.TargetingData.Targets[i]);
                        }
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
                case SpawnData.SpawnRotationMode.FromCastrerToPosition:
                    if (Context.TargetingData == null)
                    {
                        Debug.LogError("Context.TargetingData = null, Spawn Rotation fallback to caster rotation");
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

        private void AddTargetPoint(List<SpawnPoint> points, GameObject target)
        {
            if (target == null)
                return;

            Transform targetTransform = target.transform;
            points.Add(new SpawnPoint(
                targetTransform.position,
                targetTransform.rotation,
                targetTransform));
        }

        private void ApplySpawnTransform(Transform spawnedTransform, SpawnPoint point)
        {
            Transform parent = null;
            if (_spawnData.ParentToSpawnPoint)
                parent = point.Transform != null ? point.Transform : (Context.Caster != null ? Context.Caster.transform : null);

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

        private void RegisterLifetime(GameObject instance)
        {
            if (_spawnData.LifetimeType == SpawnData.SpawnLifetimeType.State)
            {
                _stateExitObjects.Add(instance);
                return;
            }

            Object.Destroy(instance, Mathf.Max(0f, _spawnData.Lifetime));
        }

        private void DestroyStateExitObjects()
        {
            for (int i = 0; i < _stateExitObjects.Count; i++)
            {
                if (_stateExitObjects[i] != null)
                    Object.Destroy(_stateExitObjects[i]);
            }

            _stateExitObjects.Clear();
        }
    }
}

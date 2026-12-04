using System.Collections.Generic;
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
    public abstract class SpawnGOAbilityModuleRuntime : AbilityModuleRuntime
    {
        private readonly AbilitySpawnData _spawnData;
        private readonly List<GameObject> _stateExitObjects = new List<GameObject>();

        protected SpawnGOAbilityModuleRuntime(AbilityContext context, AbilitySpawnModuleData spawnData) : base(context, spawnData)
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
            Transform casterTransform = Context.Caster != null ? Context.Caster.transform : null;
            AbilityTargetingData targetingData = Context.TargetingData;

            switch (_spawnData.SpawnPoint)
            {
                case AbilitySpawnData.AbilitySpawnPointType.Position:
                    {
                        if (targetingData == null)
                            break;
                        Quaternion rotation = casterTransform != null ? casterTransform.rotation : Quaternion.identity;
                        if (targetingData.Direction.sqrMagnitude > 0.0001f)
                            rotation = Quaternion.LookRotation(targetingData.Direction.normalized);

                        result.Add(new SpawnPoint(targetingData.Position, rotation, null));
                        break;
                    }

                case AbilitySpawnData.AbilitySpawnPointType.Caster:
                    if (casterTransform != null)
                    {
                        result.Add(new SpawnPoint(
                            casterTransform.position,
                            casterTransform.rotation,
                            casterTransform));
                    }
                    break;

                case AbilitySpawnData.AbilitySpawnPointType.Target:
                    if (targetingData == null)
                        break;
                    if (targetingData.Targets == null || targetingData.Targets.Count == 0)
                        break;

                    if (_spawnData.TargetMode == AbilitySpawnData.AbilitySpawnTargetMode.FirstTarget)
                    {
                        AddTargetPoint(result, targetingData.Targets[0]);
                    }
                    else
                    {
                        for (int i = 0; i < targetingData.Targets.Count; i++)
                            AddTargetPoint(result, targetingData.Targets[i]);
                    }
                    break;
            }

            return result;
        }

        private static void AddTargetPoint(List<SpawnPoint> points, GameObject target)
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
            if (_spawnData.LifetimeType == AbilitySpawnData.AbilitySpawnLifetimeType.StateExit)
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

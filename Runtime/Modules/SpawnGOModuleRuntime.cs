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

    public abstract class SpawnGOModuleRuntime : ModuleRuntime
    {
        private readonly SpawnData _spawnData;
        private readonly List<GameObject> _stateExitObjects = new List<GameObject>();
        private readonly List<GameObject> _spawnedObjects = new List<GameObject>();

        protected SpawnGOModuleRuntime(AbilityContext context, SpawnModuleData spawnData)
            : base(context, spawnData)
        {
            _spawnData = spawnData?.SpawnData ?? new SpawnData
            {
                Scale = Vector3.one,
                Lifetime = 2f
            };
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

                try
                {
                    ApplySpawnTransform(instance.transform, point);
                    OnSpawned(instance, point);
                    RegisterLifetime(instance);
                }
                catch
                {
                    if (instance != null)
                        Object.Destroy(instance);
                    throw;
                }
            }
        }

        protected abstract GameObject CreateSpawnedObject(SpawnPoint point);
        protected virtual void OnSpawned(GameObject instance, SpawnPoint point) { }

        /// <summary>
        /// Called after ModuleRuntime.Exit has run. An OnStrategyExit trigger may
        /// create objects during base.Exit, so derived modules initialize them here.
        /// </summary>
        protected virtual void BeforeDestroyStateExitObjects() { }

        public override void Exit()
        {
            try
            {
                base.Exit();
            }
            finally
            {
                try
                {
                    BeforeDestroyStateExitObjects();
                }
                finally
                {
                    DestroyStateExitObjects();
                    _spawnedObjects.Clear();
                }
            }
        }

        protected override void OnAbortEnter()
        {
            try
            {
                base.OnAbortEnter();
            }
            finally
            {
                DestroyAllSpawnedObjects();
            }
        }

        private List<SpawnPoint> ResolveSpawnPoints()
        {
            List<SpawnPoint> result = new List<SpawnPoint>();
            GameObject caster = Context != null ? Context.Caster : null;

            switch (_spawnData.SpawnPoint)
            {
                case SpawnData.SpawnPointType.Position:
                {
                    if ((Context == null || Context.TargetingData == null) && caster == null)
                    {
                        Debug.LogError("Cannot resolve a Position spawn point without targeting data or a caster.");
                        break;
                    }

                    Vector3 position = caster != null ? caster.transform.position : Vector3.zero;
                    Quaternion rotation = GetSpawnRotation();
                    Transform transform = caster != null ? caster.transform : null;

                    if (Context != null && Context.TargetingData != null)
                        position = Context.TargetingData.Position;

                    result.Add(new SpawnPoint(position, rotation, transform));
                    break;
                }

                case SpawnData.SpawnPointType.Caster:
                {
                    if (caster == null)
                    {
                        Debug.LogError("Cannot spawn at Caster because AbilityContext.Caster is null.");
                        break;
                    }

                    result.Add(new SpawnPoint(
                        caster.transform.position,
                        GetSpawnRotation(),
                        caster.transform));
                    break;
                }

                case SpawnData.SpawnPointType.Target:
                {
                    if (Context?.TargetingData?.Targets == null ||
                        Context.TargetingData.Targets.Count == 0)
                    {
                        Debug.LogWarning("No targets were supplied; target-based spawning was skipped.");
                        break;
                    }

                    if (_spawnData.TargetMode == SpawnData.SpawnTargetMode.FirstTarget)
                    {
                        for (int i = 0; i < Context.TargetingData.Targets.Count; i++)
                        {
                            if (Context.TargetingData.Targets[i] == null)
                                continue;

                            AddTargetPoint(result, Context.TargetingData.Targets[i]);
                            break;
                        }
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
            Transform casterTransform = Context != null && Context.Caster != null
                ? Context.Caster.transform
                : null;
            Quaternion rotation = casterTransform != null ? casterTransform.rotation : Quaternion.identity;

            switch (_spawnData.RotationMode)
            {
                case SpawnData.SpawnRotationMode.CasterForward:
                    if (casterTransform != null && casterTransform.forward.sqrMagnitude > 0.0001f)
                        rotation = Quaternion.LookRotation(casterTransform.forward);
                    break;

                case SpawnData.SpawnRotationMode.ToPosition:
                    if (Context?.TargetingData == null || casterTransform == null)
                    {
                        Debug.LogWarning("ToPosition rotation requires a caster and TargetingData; caster rotation was used.");
                        break;
                    }

                    Vector3 direction = Context.TargetingData.Position - casterTransform.position;
                    if (direction.sqrMagnitude > 0.0001f)
                        rotation = Quaternion.LookRotation(direction.normalized);
                    break;

                case SpawnData.SpawnRotationMode.TargetNormal:
                {
                    if (Context?.TargetingData == null ||
                        Context.TargetingData.Normal.sqrMagnitude <= 0.0001f)
                    {
                        Debug.LogWarning("TargetNormal rotation requires a non-zero TargetingData.Normal; caster rotation was used.");
                        break;
                    }

                    Vector3 normal = Context.TargetingData.Normal.normalized;
                    Vector3 forward = casterTransform != null
                        ? casterTransform.forward
                        : Vector3.forward;
                    forward = Vector3.ProjectOnPlane(forward, normal);

                    if (forward.sqrMagnitude <= 0.0001f)
                        forward = Vector3.ProjectOnPlane(Vector3.forward, normal);
                    if (forward.sqrMagnitude <= 0.0001f)
                        forward = Vector3.ProjectOnPlane(Vector3.right, normal);

                    rotation = Quaternion.LookRotation(forward.normalized, normal);
                    break;
                }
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
            Transform parent = _spawnData.ParentToSpawnPoint ? point.Transform : null;

            if (parent != null)
                spawnedTransform.SetParent(parent, true);

            spawnedTransform.position = point.Position;
            spawnedTransform.rotation = point.Rotation;

            if (parent != null)
            {
                spawnedTransform.localPosition += _spawnData.LocalPositionOffset;
                spawnedTransform.localRotation =
                    spawnedTransform.localRotation * Quaternion.Euler(_spawnData.LocalRotationOffset);
            }
            else
            {
                spawnedTransform.position += point.Rotation * _spawnData.LocalPositionOffset;
                spawnedTransform.rotation =
                    point.Rotation * Quaternion.Euler(_spawnData.LocalRotationOffset);
            }

            spawnedTransform.localScale = _spawnData.Scale;
        }

        private void RegisterLifetime(GameObject instance)
        {
            _spawnedObjects.Add(instance);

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

        private void DestroyAllSpawnedObjects()
        {
            for (int i = 0; i < _spawnedObjects.Count; i++)
            {
                if (_spawnedObjects[i] != null)
                    Object.Destroy(_spawnedObjects[i]);
            }

            _stateExitObjects.Clear();
            _spawnedObjects.Clear();
        }
    }
}

using System;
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

        protected SpawnGOModuleRuntime(AbilityContext context, SpawnModuleData spawnData)
            : base(context, spawnData)
        {
            if (spawnData.SpawnData == null)
                throw new ArgumentException("Spawn configuration is required.", nameof(spawnData));

            string validationError = spawnData.SpawnData.GetValidationError();
            if (!string.IsNullOrEmpty(validationError))
                throw new ArgumentException(validationError, nameof(spawnData));

            _spawnData = spawnData.SpawnData;
        }

        protected sealed override void Execute()
        {
            SpawnPoint point = ResolveSpawnPoint();
            GameObject instance = CreateSpawnedObject(point);
            if (instance == null)
                return;

            try
            {
                ApplySpawnTransform(instance.transform, point);
                RegisterLifetime(instance);
                OnSpawned(instance, point);
            }
            catch
            {
                _stateExitObjects.Remove(instance);
                if (instance != null)
                    UnityEngine.Object.Destroy(instance);
                throw;
            }
        }

        protected abstract GameObject CreateSpawnedObject(SpawnPoint point);
        protected virtual void OnSpawned(GameObject instance, SpawnPoint point) { }
        protected virtual void BeforeStateExitObjectsDestroyed() { }

        public override void Exit()
        {
            List<Exception> exceptions = null;

            try
            {
                base.Exit();
            }
            catch (Exception exception)
            {
                exceptions = new List<Exception> { exception };
            }

            try
            {
                BeforeStateExitObjectsDestroyed();
            }
            catch (Exception exception)
            {
                if (exceptions == null)
                    exceptions = new List<Exception>();
                exceptions.Add(exception);
            }
            finally
            {
                DestroyStateExitObjects();
            }

            if (exceptions != null)
                throw new AggregateException("Spawn module failed during exit.", exceptions);
        }

        private SpawnPoint ResolveSpawnPoint()
        {
            Transform casterTransform = Context.Caster.transform;
            Vector3 position;

            switch (_spawnData.SpawnPoint)
            {
                case SpawnData.SpawnPointType.Position:
                    if (Context.TargetingData == null)
                        throw new InvalidOperationException(
                            "Spawn point is configured as Position, but the ability has no targeting data.");

                    position = Context.TargetingData.Position;
                    break;

                case SpawnData.SpawnPointType.Caster:
                    position = casterTransform.position;
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return new SpawnPoint(position, GetSpawnRotation(), casterTransform);
        }

        private Quaternion GetSpawnRotation()
        {
            Transform casterTransform = Context.Caster.transform;

            switch (_spawnData.RotationMode)
            {
                case SpawnData.SpawnRotationMode.CasterForward:
                    return casterTransform.rotation;

                case SpawnData.SpawnRotationMode.ToPosition:
                    if (Context.TargetingData == null)
                        throw new InvalidOperationException(
                            "Spawn rotation is configured as ToPosition, but the ability has no targeting data.");

                    Vector3 direction = Context.TargetingData.Position - casterTransform.position;
                    return direction.sqrMagnitude > Mathf.Epsilon
                        ? Quaternion.LookRotation(direction.normalized)
                        : casterTransform.rotation;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ApplySpawnTransform(Transform spawnedTransform, SpawnPoint point)
        {
            Transform parent = _spawnData.ParentToSpawnPoint ? point.Transform : null;
            if (parent != null)
                spawnedTransform.SetParent(parent, true);

            spawnedTransform.SetPositionAndRotation(point.Position, point.Rotation);

            if (parent != null)
            {
                spawnedTransform.localPosition += _spawnData.LocalPositionOffset;
                spawnedTransform.localRotation *= Quaternion.Euler(_spawnData.LocalRotationOffset);
            }
            else
            {
                spawnedTransform.position += point.Rotation * _spawnData.LocalPositionOffset;
                spawnedTransform.rotation *= Quaternion.Euler(_spawnData.LocalRotationOffset);
            }

            spawnedTransform.localScale = _spawnData.Scale;
        }

        private void RegisterLifetime(GameObject instance)
        {
            switch (_spawnData.LifetimeType)
            {
                case SpawnData.SpawnLifetimeType.State:
                    _stateExitObjects.Add(instance);
                    break;

                case SpawnData.SpawnLifetimeType.Detached:
                    UnityEngine.Object.Destroy(instance, Mathf.Max(0f, _spawnData.Lifetime));
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void DestroyStateExitObjects()
        {
            for (int i = 0; i < _stateExitObjects.Count; i++)
            {
                if (_stateExitObjects[i] != null)
                    UnityEngine.Object.Destroy(_stateExitObjects[i]);
            }

            _stateExitObjects.Clear();
        }
    }
}
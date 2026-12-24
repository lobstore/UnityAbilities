using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public class AbilityObject : MonoBehaviour
    {
        [SerializeReference] private List<AbilityObjectModuleDefinition> ModuleFactories = new List<AbilityObjectModuleDefinition>();

        private readonly List<AbilityObjectModuleRuntime> _modules = new List<AbilityObjectModuleRuntime>();
        private bool _initializationAttempted;
        private bool _isInitialized;
        private bool _isDestroyed;

        public bool IsInitialized => _isInitialized;

        public void Initialize(AbilityContext context)
        {
            if (_isDestroyed)
                throw new ObjectDisposedException(nameof(AbilityObject));
            if (_initializationAttempted)
                throw new InvalidOperationException("An ability object can only be initialized once.");
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            _initializationAttempted = true;

            try
            {
                if (ModuleFactories != null)
                {
                    foreach (AbilityObjectModuleDefinition definition in ModuleFactories)
                    {
                        if (definition == null)
                            throw new InvalidOperationException("Ability object contains a null module definition.");

                        if (!string.IsNullOrWhiteSpace(definition.ValidationError))
                            throw new InvalidOperationException(
                                $"Module '{definition.GetType().Name}': {definition.ValidationError}");
                    }

                    foreach (AbilityObjectModuleDefinition definition in ModuleFactories)
                    {
                        AbilityObjectModuleRuntime runtime = definition.Create(context, this);
                        if (runtime == null)
                            throw new InvalidOperationException(
                                $"Module definition '{definition.GetType().Name}' returned a null runtime.");

                        _modules.Add(runtime);
                    }
                }

                _isInitialized = true;
            }
            catch
            {
                DisposeModules();
                throw;
            }
        }

        private void Update()
        {
            if (!_isInitialized || _isDestroyed)
                return;

            try
            {
                for (int i = 0; i < _modules.Count; i++)
                    _modules[i].Update(Time.deltaTime);
            }
            catch (Exception exception)
            {
                HandleModuleException(exception);
            }
        }

        private void FixedUpdate()
        {
            if (!_isInitialized || _isDestroyed)
                return;

            try
            {
                for (int i = 0; i < _modules.Count; i++)
                    _modules[i].PhysicsUpdate(Time.fixedDeltaTime);
            }
            catch (Exception exception)
            {
                HandleModuleException(exception);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isInitialized || _isDestroyed || other == null)
                return;

            try
            {
                for (int i = 0; i < _modules.Count; i++)
                    _modules[i].OnTriggerEnter(other);
            }
            catch (Exception exception)
            {
                HandleModuleException(exception);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!_isInitialized || _isDestroyed || other == null)
                return;

            try
            {
                for (int i = 0; i < _modules.Count; i++)
                    _modules[i].OnTriggerExit(other);
            }
            catch (Exception exception)
            {
                HandleModuleException(exception);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (!_isInitialized || _isDestroyed || other == null)
                return;

            try
            {
                for (int i = 0; i < _modules.Count; i++)
                    _modules[i].OnTriggerStay(other);
            }
            catch (Exception exception)
            {
                HandleModuleException(exception);
            }
        }

        private void OnDestroy()
        {
            _isDestroyed = true;
            DisposeModules();
        }

        private void HandleModuleException(Exception exception)
        {
            _isDestroyed = true;
            DisposeModules();
            Debug.LogException(exception, this);
            Destroy(gameObject);
        }

        private void DisposeModules()
        {
            List<Exception> exceptions = null;

            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                try
                {
                    _modules[i]?.Dispose();
                }
                catch (Exception exception)
                {
                    if (exceptions == null)
                        exceptions = new List<Exception>();
                    exceptions.Add(exception);
                }
            }

            _modules.Clear();
            _isInitialized = false;

            if (exceptions != null)
                Debug.LogException(new AggregateException("Ability object module cleanup failed.", exceptions), this);
        }
    }
}
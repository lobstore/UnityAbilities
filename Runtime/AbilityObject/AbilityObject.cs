using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public class AbilityObject : MonoBehaviour
    {
        [SerializeReference] private List<AbilityObjectModuleDefinition> ModuleFactories = new List<AbilityObjectModuleDefinition>();
        private readonly List<AbilityObjectModuleRuntime> _modules = new List<AbilityObjectModuleRuntime>();
        private bool _initializing;
        private bool _initialized;

        public bool IsInitialized => _initialized;

        public void Initialize(AbilityContext context)
        {
            if (_initialized)
                return;

            if (_initializing)
                throw new InvalidOperationException("AbilityObject initialization is already in progress.");

            if (context == null)
                throw new ArgumentNullException(nameof(context));

            _initializing = true;
            try
            {
                if (ModuleFactories != null)
                {
                    foreach (AbilityObjectModuleDefinition definition in ModuleFactories)
                    {
                        if (definition == null)
                            continue;

                        AbilityObjectModuleRuntime module = definition.Create(context, this);
                        if (module == null)
                        {
                            throw new InvalidOperationException(
                                "AbilityObject module definition " + definition.GetType().Name + " returned null.");
                        }

                        _modules.Add(module);
                    }
                }

                _initialized = true;
            }
            catch
            {
                DisposeModules();
                throw;
            }
            finally
            {
                _initializing = false;
            }
        }

        private void Update()
        {
            if (!_initialized)
                return;

            for (int i = 0; i < _modules.Count; i++)
                _modules[i].Update(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (!_initialized)
                return;

            for (int i = 0; i < _modules.Count; i++)
                _modules[i].PhysicsUpdate(Time.fixedDeltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_initialized)
                return;

            for (int i = 0; i < _modules.Count; i++)
                _modules[i].OnTriggerEnter(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!_initialized)
                return;

            for (int i = 0; i < _modules.Count; i++)
                _modules[i].OnTriggerExit(other);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!_initialized)
                return;

            for (int i = 0; i < _modules.Count; i++)
                _modules[i].OnTriggerStay(other);
        }

        private void OnDestroy()
        {
            DisposeModules();
            _initialized = false;
        }

        private void DisposeModules()
        {
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                try
                {
                    _modules[i].Dispose();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, this);
                }
            }

            _modules.Clear();
        }
    }
}

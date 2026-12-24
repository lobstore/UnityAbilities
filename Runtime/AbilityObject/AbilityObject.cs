using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public class AbilityObject : MonoBehaviour
    {
        [SerializeReference] private List<AbilityObjectModuleDefinition> ModuleFactories = new List<AbilityObjectModuleDefinition>();
        private readonly List<AbilityObjectModuleRuntime> _modules = new List<AbilityObjectModuleRuntime>();
        private bool _initialized;

        public bool IsInitialized => _initialized;

        public void Initialize(AbilityContext context)
        {
            if (_initialized)
            {
                Debug.LogWarning("AbilityObject was initialized more than once. Subsequent initialization was ignored.", this);
                return;
            }

            if (context == null)
            {
                Debug.LogError("AbilityObject cannot be initialized without an AbilityContext.", this);
                return;
            }

            // Set the guard before creating modules, so re-entrant initialization
            // cannot register the same runtime modules twice.
            _initialized = true;

            if (ModuleFactories == null)
                return;

            foreach (AbilityObjectModuleDefinition definition in ModuleFactories)
            {
                if (definition == null)
                    continue;

                try
                {
                    AbilityObjectModuleRuntime module = definition.Create(context, this);
                    if (module != null)
                        _modules.Add(module);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, this);
                }
            }
        }

        private void Update()
        {
            for (int i = 0; i < _modules.Count; i++)
                _modules[i].Update(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            for (int i = 0; i < _modules.Count; i++)
                _modules[i].PhysicsUpdate(Time.fixedDeltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            for (int i = 0; i < _modules.Count; i++)
                _modules[i].OnTriggerEnter(other);
        }

        private void OnTriggerExit(Collider other)
        {
            for (int i = 0; i < _modules.Count; i++)
                _modules[i].OnTriggerExit(other);
        }

        private void OnTriggerStay(Collider other)
        {
            for (int i = 0; i < _modules.Count; i++)
                _modules[i].OnTriggerStay(other);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _modules.Count; i++)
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

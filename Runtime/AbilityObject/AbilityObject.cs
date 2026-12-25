using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public class AbilityObject : MonoBehaviour
    {
        [SerializeReference] private List<AbilityObjectModuleDefinition> ModuleFactories = new List<AbilityObjectModuleDefinition>();

        private List<AbilityObjectModuleRuntime> _modules = new List<AbilityObjectModuleRuntime>();
        private bool _initialized;

        public void Initialize(AbilityContext context)
        {
            if (_initialized)
                return;
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            var modules = new List<AbilityObjectModuleRuntime>(ModuleFactories?.Count ?? 0);
            if (ModuleFactories != null)
            {
                foreach (var definition in ModuleFactories)
                {
                    if (definition == null)
                        continue;

                    var module = definition.Create(context, this);
                    if (module != null)
                        modules.Add(module);
                }
            }

            _modules = modules;
            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized)
                return;

            foreach (var module in _modules)
                module.Update(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (!_initialized)
                return;

            foreach (var module in _modules)
                module.PhysicsUpdate(Time.fixedDeltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_initialized)
                return;

            foreach (var module in _modules)
                module.OnTriggerEnter(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!_initialized)
                return;

            foreach (var module in _modules)
                module.OnTriggerExit(other);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!_initialized)
                return;

            foreach (var module in _modules)
                module.OnTriggerStay(other);
        }
    }
}
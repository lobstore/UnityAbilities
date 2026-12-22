using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace LOGIYGames.Abilities
{
    public class AbilityObject : MonoBehaviour
    {
        public UnityEvent Collided = new();
        [SerializeReference] private List<AbilityObjectModuleDefinition> ModuleFactories = new();
        private List<AbilityObjectModuleRuntime> _modules = new();
        public void Initialize(AbilityContext context)
        {
            foreach (var item in ModuleFactories)
            {
                _modules.Add(item.Create(context, this));
            }
        }
        void Update()
        {
            foreach (var item in _modules)
            {
                item.Update(Time.deltaTime);
            }
        }
        private void FixedUpdate()
        {
            foreach (var item in _modules)
            {
                item.PhysicsUpdate(Time.fixedDeltaTime);
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            Collided.Invoke();
            foreach (var item in _modules)
            {
                item.OnTriggerEnter(other);
            }
        }
        private void OnTriggerExit(Collider other)
        {
            foreach (var item in _modules)
            {
                item.OnTriggerExit(other);
            }
        }
        private void OnTriggerStay(Collider other)
        {
            foreach (var item in _modules)
            {
                item.OnTriggerStay(other);
            }
        }
    }
}

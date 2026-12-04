using LOGIYGames.Abilities;
using LOGIYGames.Timers;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames
{
    [Serializable]
    public abstract class AbilityObjectModuleDefinition
    {
        public abstract AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject);
    }
    public abstract class AbilityObjectModuleRuntime
    {
        protected AbilityContext Context { get; private set; }
        protected AbilityObject AbilityObject { get; private set; }
        public AbilityObjectModuleRuntime(AbilityContext context, AbilityObject abilityObject)
        {
            Context = context;
        }
        public virtual void Update(float deltaTime)
        {
        }
        public virtual void PhysicsUpdate(float deltaTime)
        {
        }
        public virtual void OnTriggerEnter(Collider other)
        {
        }
        public virtual void OnTriggerExit(Collider other)
        {
        }
        public virtual void OnTriggerStay(Collider other)
        {
        }
    }
    public class AbilityObjectMoveModuleRuntime : AbilityObjectModuleRuntime
    {
        Rigidbody rb;
        public AbilityObjectMoveModuleRuntime(AbilityContext context, AbilityObject abilityObject) : base(context, abilityObject)
        {
            rb = AbilityObject.GetComponent<Rigidbody>();
            rb.isKinematic = false;
        }
        public override void PhysicsUpdate(float deltaTime)
        {
            base.PhysicsUpdate(deltaTime);
            rb.AddForce(AbilityObject.transform.forward);
        }
    }
    [Serializable]
    public class AbilityObjectMoveModuleDefinition : AbilityObjectModuleDefinition
    {
        public override AbilityObjectModuleRuntime Create(AbilityContext context, AbilityObject abilityObject)
        {
            return new AbilityObjectMoveModuleRuntime(context, abilityObject);
        }
    }

    public class AbilityObject : MonoBehaviour
    {
        [SerializeReference] private List<AbilityObjectModuleDefinition> ModuleFactories;
        private List<AbilityObjectModuleRuntime> _modules = new();
        public void Initialize(AbilityContext context)
        {
            foreach (var item in ModuleFactories)
            {
                _modules.Add(item.Create(context, this));
            }
        }
        // Update is called once per frame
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

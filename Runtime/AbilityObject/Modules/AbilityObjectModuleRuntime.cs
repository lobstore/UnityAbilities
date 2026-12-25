using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityObjectModuleRuntime
    {
        protected AbilityContext Context { get; }
        protected AbilityObject AbilityObject { get; }

        protected AbilityObjectModuleRuntime(AbilityContext context, AbilityObject abilityObject)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            AbilityObject = abilityObject != null ? abilityObject : throw new ArgumentNullException(nameof(abilityObject));
        }

        protected Rigidbody RequireRigidbody()
        {
            var body = AbilityObject.GetComponent<Rigidbody>();
            if (body == null)
                throw new InvalidOperationException($"{AbilityObject.name} requires a Rigidbody for {GetType().Name}.");

            body.isKinematic = false;
            return body;
        }

        public virtual void Update(float deltaTime) { }
        public virtual void PhysicsUpdate(float deltaTime) { }
        public virtual void OnTriggerEnter(Collider other) { }
        public virtual void OnTriggerExit(Collider other) { }
        public virtual void OnTriggerStay(Collider other) { }
    }
}
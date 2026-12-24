using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityObjectModuleRuntime : IDisposable
    {
        protected AbilityContext Context { get; }
        protected AbilityObject AbilityObject { get; }

        protected AbilityObjectModuleRuntime(AbilityContext context, AbilityObject abilityObject)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            AbilityObject = abilityObject != null
                ? abilityObject
                : throw new ArgumentNullException(nameof(abilityObject));
        }

        public virtual void Update(float deltaTime) { }
        public virtual void PhysicsUpdate(float deltaTime) { }
        public virtual void OnTriggerEnter(Collider other) { }
        public virtual void OnTriggerExit(Collider other) { }
        public virtual void OnTriggerStay(Collider other) { }

        /// <summary>Release resources owned by this runtime module.</summary>
        public virtual void Dispose() { }
    }
}
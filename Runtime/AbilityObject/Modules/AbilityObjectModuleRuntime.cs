using UnityEngine;

namespace LOGIYGames.Abilities
{
    public abstract class AbilityObjectModuleRuntime
    {
        protected AbilityContext Context { get; private set; }
        protected AbilityObject AbilityObject { get; private set; }

        protected AbilityObjectModuleRuntime(AbilityContext context, AbilityObject abilityObject)
        {
            Context = context;
            AbilityObject = abilityObject;
        }

        public virtual void Update(float deltaTime) { }
        public virtual void PhysicsUpdate(float deltaTime) { }
        public virtual void OnTriggerEnter(Collider other) { }
        public virtual void OnTriggerExit(Collider other) { }
        public virtual void OnTriggerStay(Collider other) { }

        /// <summary>Release subscriptions or other resources owned by this module.</summary>
        public virtual void Dispose() { }
    }
}

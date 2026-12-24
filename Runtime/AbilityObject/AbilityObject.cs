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
        private bool _initializationScheduled;
        private float _pendingInitializationTime;
        private AbilityContext _pendingInitializationContext;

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

        /// <summary>
        /// Schedules initialization relative to this object's creation time.
        /// The timer belongs to the spawned object, not to the ability phase that spawned it.
        /// </summary>
        public void InitializeAfterDelay(float delay, AbilityContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            if (_initialized)
                return;

            if (_initializing)
                throw new InvalidOperationException("AbilityObject initialization is already in progress.");

            if (_initializationScheduled)
                return;

            delay = Mathf.Max(0f, delay);
            if (delay <= 0f)
            {
                Initialize(context);
                return;
            }

            _pendingInitializationContext = context;
            _pendingInitializationTime = Time.time + delay;
            _initializationScheduled = true;
        }

        private void Update()
        {
            if (_initializationScheduled && Time.time >= _pendingInitializationTime)
            {
                AbilityContext context = _pendingInitializationContext;
                _pendingInitializationContext = null;
                _initializationScheduled = false;

                try
                {
                    if (context != null && !_initialized)
                        Initialize(context);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, this);
                    Destroy(gameObject);
                    return;
                }
            }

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
            _pendingInitializationContext = null;
            _initializationScheduled = false;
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

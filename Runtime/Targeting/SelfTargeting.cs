using System;
using System.Collections.Generic;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public sealed class SelfTargetingDefinition : AbilityTargetingStrategyDefinition
    {
        public override AbilityTargetingStrategyRuntime Create(AbilityContext context)
        {
            return new SelfTargetingRuntime(context);
        }
    }

    public sealed class SelfTargetingRuntime : AbilityTargetingStrategyRuntime
    {
        private bool _completed;

        public SelfTargetingRuntime(AbilityContext context) : base(context) { }

        public override void Enter()
        {
            GameObject caster = Context.Caster;

            Context.SetTargetingData(new AbilityTargetingData
            {
                Position = caster != null ? caster.transform.position : Vector3.zero,
                Direction = caster != null ? caster.transform.forward : Vector3.forward,
                Targets = caster != null
                    ? new List<GameObject> { caster }
                    : new List<GameObject>()
            });

            _completed = true;
        }

        public override AbilityTargetingStatus Update()
        {
            return _completed
                ? AbilityTargetingStatus.Completed
                : AbilityTargetingStatus.Pending;
        }
    }
}

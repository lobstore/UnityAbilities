using System;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Applies input-provider values to the targeting data before targeting-state modules run.
    /// The provider is responsible for resolving camera-dependent values for player input.
    /// AI providers can supply equivalent world-space values directly.
    /// </summary>
    [Serializable]
    public abstract class AbilityTargetingStrategyDefinition
    {
        public abstract void Apply(AbilityContext context);
    }

    /// <summary>
    /// Copies the world-space point selected by the input provider to TargetingData.Position.
    /// </summary>
    [Serializable]
    public sealed class AbilityTargetPositionStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        public override void Apply(AbilityContext context)
        {
            if (context == null || !context.HasTargetingInputData)
                return;

            context.GetOrCreateTargetingData().Position = context.TargetingInputData.Position;
        }
    }

    /// <summary>
    /// Copies the direction resolved from the player's camera by the input provider
    /// to TargetingData.Direction. This strategy does not access Camera or Camera.main,
    /// so AI providers can pass their own direction.
    /// </summary>
    [Serializable]
    public sealed class AbilityTargetDirectionFromCameraStrategyDefinition : AbilityTargetingStrategyDefinition
    {
        public override void Apply(AbilityContext context)
        {
            if (context == null || !context.HasTargetingInputData)
                return;

            context.GetOrCreateTargetingData().Direction = context.TargetingInputData.Direction;
        }
    }
}

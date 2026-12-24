using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Contract for objects that can be resolved as ability targets.
    /// Implement this interface on a MonoBehaviour attached to the target root.
    /// </summary>
    public interface IAbilityTarget
    {
        GameObject TargetObject { get; }
        Transform TargetTransform { get; }
        bool IsValidTarget(GameObject caster);
    }

    /// <summary>
    /// Marks a GameObject hierarchy as a valid ability target.
    /// Place this component on the logical target root; colliders may live on children.
    /// </summary>
    [DisallowMultipleComponent]
    public class AbilityTargetable : MonoBehaviour, IAbilityTarget
    {
        [SerializeField] private Transform targetPoint;
        [SerializeField] private bool canBeTargeted = true;
        [SerializeField] private bool allowCasterSelfTargeting;

        public GameObject TargetObject => gameObject;
        public Transform TargetTransform => targetPoint != null ? targetPoint : transform;

        public virtual bool IsValidTarget(GameObject caster)
        {
            if (!isActiveAndEnabled || !canBeTargeted || TargetTransform == null)
                return false;

            if (allowCasterSelfTargeting || caster == null)
                return true;

            Transform casterTransform = caster.transform;
            return transform != casterTransform && !transform.IsChildOf(casterTransform);
        }

        public void SetCanBeTargeted(bool value)
        {
            canBeTargeted = value;
        }
    }
}

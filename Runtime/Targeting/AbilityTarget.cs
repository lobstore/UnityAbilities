using UnityEngine;

namespace LOGIYGames.Abilities
{
    /// <summary>
    /// Optional marker for the root object that should be selected when one or more
    /// child colliders are hit by a target query or a player click.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AbilityTarget : MonoBehaviour
    {
        public static GameObject Resolve(GameObject candidate)
        {
            if (candidate == null)
                return null;

            AbilityTarget marker = candidate.GetComponentInParent<AbilityTarget>();
            if (marker != null)
                return marker.gameObject;

            Rigidbody attachedBody = candidate.GetComponentInParent<Rigidbody>();
            return attachedBody != null ? attachedBody.gameObject : candidate;
        }
    }
}

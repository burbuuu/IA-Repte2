using UnityEngine;

namespace Assets.Scripts.PEC2.Flocking
{
    // Flock manager variant whose goal is an external leader (driven by its own AI,
    // e.g. a behaviour tree). The flock moves exactly like the base manager, but
    // instead of wandering randomly it follows the leader.
    public class LeaderFlockManager : FlockManager
    {
        [Header("Leader Settings")]
        [SerializeField] private Transform leader;
        [SerializeField, Min(0f)] private float followDistance = 0.2f;
        [SerializeField] private float heightOffset = 1f;
        [SerializeField, Min(0f)] private float goalSpread = 1f;

        public Transform Leader
        {
            get => leader;
            set => leader = value;
        }

        protected override void Start()
        {
            if (leader == null)
            {
                Debug.LogWarning("LeaderFlockManager has no leader assigned. Falling back to a wandering goal.");
            }

            base.Start();
        }

        // Spawn scattered around the leader instead of around the manager
        protected override Vector3 GetSpawnPosition()
        {
            Vector3 position = base.GetSpawnPosition();
            if (leader == null)
            {
                return position;
            }

            return position - transform.position + leader.position + Vector3.up * heightOffset;
        }

        protected override Vector3 GetGoalPosition()
        {
            // Without a leader keep the original wandering behaviour
            if (leader == null)
            {
                return base.GetGoalPosition();
            }

            Vector3 goal = leader.position - leader.forward * followDistance + Vector3.up * heightOffset;
            if (goalSpread > 0f)
            {
                goal += Random.insideUnitSphere * goalSpread;
            }

            return goal;
        }
    }
}

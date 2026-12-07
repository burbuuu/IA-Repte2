using System.Collections;
using UnityEngine;

namespace Assets.Scripts.PEC2.Flocking
{
    public class FlockManager : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int flockSize;
        
        [Header("Spawn Settings")]
        [SerializeField, Min(0f)] private float spawnRadius = 1f;
        [SerializeField] private float minSpawnHeight = 1f;
        private Flock[] flock;

        public Flock[] Flock => flock;
        public Vector3 goalPosition { get; protected set; }

        [Header("Flocking Settings")]
        [SerializeField] private float wanderingGoalRadius = 2f;
        [Min(0.01f)] public float goalChangeInterval = 2f;
        
        [Range(0.0f, 15.0f)]
        public float minSpeed = 1f;
        [Range(0.0f, 10.0f)]
        public float maxSpeed = 2f;
        [Range(1.0f, 15.0f)]
        public float neighbourDistance = 3f;
        [Range(0.0f, 5.0f)]
        public float rotationSpeed = 2f;
        [Min(0f)] public float cohesionWeight = 1f;
        [Min(0f)] public float alignmentWeight = 1f;
        [Min(0f)] public float separationWeight = 1.5f;
        [Min(0f)] public float goalWeight = 0.4f;
        [Min(0f)] public float randomJitter = 0.2f;
        [Min(0f)] public float speedChangeRate = 1f;
        [Min(0.01f)] public float updateInterval = 0.25f;

        [Header("Floor Avoidance")]
        public float floorHeight;
        [Min(0f)] public float floorAvoidDistance = 0.5f;
        public LayerMask groundLayer = ~0;

        protected virtual void Start()
        {
            goalPosition = GetGoalPosition();
            flock = new Flock[Mathf.Max(0, flockSize)];
            for (int i = 0; i < flockSize; i++)
            {
                Vector3 position = GetSpawnPosition();
                Vector3 direction = Random.onUnitSphere;

                if (prefab == null)
                {
                    Debug.LogWarning("Flock prefab is null.");
                    continue;
                }

                Flock flockMember = Instantiate(prefab, position, Quaternion.LookRotation(direction)).GetComponent<Flock>();
                if (flockMember == null)
                {
                    Debug.LogWarning("Flock script not present on prefab.");
                    continue;
                }
                flock[i] = flockMember;
                flockMember.Initialize(this, direction);
            }

            StartCoroutine(UpdateGoal());
        }

        // Periodically refreshes the goal the flock is attracted to
        private IEnumerator UpdateGoal()
        {
            while (true)
            {
                yield return new WaitForSeconds(Mathf.Max(0.01f, goalChangeInterval));
                goalPosition = GetGoalPosition();
            }
        }
        
        protected virtual Vector3 GetSpawnPosition()
        {
            Vector3 offset = Random.insideUnitSphere * spawnRadius;
            Vector3 position = transform.position + offset;
            position.y = Mathf.Max(position.y, minSpawnHeight);
            return position;
        }

        // Wandering goal. Overwrite this method to change the flock behaviour
        protected virtual Vector3 GetGoalPosition()
        {
            return transform.position + new Vector3(Random.Range(-wanderingGoalRadius, wanderingGoalRadius),
                Random.Range(-wanderingGoalRadius, wanderingGoalRadius), Random.Range(-wanderingGoalRadius, wanderingGoalRadius));
        }
    }
}
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.PEC2.Flocking
{
    public class FlockManager : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int flockSize;
        [SerializeField] private float flockRardius = 5f;
        private Flock[] flock;

        public Flock[] Flock => flock;
        public Vector3 goalPosition { get; private set; }

        [Header("Flocking Settings")]
        [Range(0.0f, 5.0f)]
        public float minSpeed = 1f;
        [Range(0.0f, 5.0f)]
        public float maxSpeed = 2f;
        [Range(1.0f, 10.0f)]
        public float neighbourDistance = 3f;
        [Range(0.0f, 5.0f)]
        public float rotationSpeed = 2f;
        [Min(0f)] public float cohesionWeight = 1f;
        [Min(0f)] public float alignmentWeight = 1f;
        [Min(0f)] public float separationWeight = 1.5f;
        [Min(0f)] public float separationDistance = 1.5f;
        [Min(0f)] public float goalWeight = 0.4f;
        [Min(0f)] public float randomJitter = 0.2f;
        [Min(0f)] public float speedChangeRate = 1f;
        [Min(0.01f)] public float updateInterval = 0.25f;
        [Min(0.01f)] public float goalChangeInterval = 2f;

        [Header("Floor Avoidance")]
        public float floorHeight;
        [Min(0f)] public float floorAvoidDistance = 0.5f;
        public LayerMask groundLayer = ~0;

        private void Start()
        {
            goalPosition = GetRandomGoalPosition();
            flock = new Flock[Mathf.Max(0, flockSize)];
            for (int i = 0; i < flockSize; i++)
            {
                Vector3 position = this.transform.position + new Vector3(Random.Range(-flockRardius, flockRardius), 
                    Random.Range(-flockRardius, flockRardius), Random.Range(-flockRardius, flockRardius));
                Vector3 direction = Random.insideUnitSphere.normalized;

                if (prefab == null)
                {
                    Debug.LogWarning("Flock prefab is null. Skipping flock member creation.");
                    continue;
                }

                Flock flockMember = Instantiate(prefab, position, Quaternion.LookRotation(direction)).GetComponent<Flock>();
                if (flockMember == null)
                {
                    Debug.LogWarning("Flock script not present on prefab. Skipping flock member creation.");
                    continue;
                }
                flock[i] = flockMember;
                flockMember.Initialize(this, direction);
            }

            StartCoroutine(WanderGoal());
        }

        private IEnumerator WanderGoal()
        {
            while (true)
            {
                yield return new WaitForSeconds(Mathf.Max(0.01f, goalChangeInterval));
                goalPosition = GetRandomGoalPosition();
            }
        }

        private Vector3 GetRandomGoalPosition()
        {
            return transform.position + new Vector3(Random.Range(-flockRardius, flockRardius),
                Random.Range(-flockRardius, flockRardius), Random.Range(-flockRardius, flockRardius));
        }
    }
}
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.PEC2.Flocking
{
    public class Flock : MonoBehaviour
    {
        private FlockManager flockManager;
        private float speed;
        private float targetSpeed;
        private Vector3 direction;

        public void Initialize(FlockManager flockManager, Vector3 direction)
        {
            this.flockManager = flockManager;
            if (flockManager == null)
            {
                enabled = false;
                return;
            }

            float minSpeed = Mathf.Min(flockManager.minSpeed, flockManager.maxSpeed);
            float maxSpeed = Mathf.Max(flockManager.minSpeed, flockManager.maxSpeed);
            speed = Random.Range(minSpeed, maxSpeed);
            targetSpeed = speed;
            this.direction = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
            StartCoroutine(Flocking());
        }

        private void Update()
        {
            // If the flock memeber is near the floor, adjust its direction so it moves away from the floor
            if (IsNearFloor())
            {
                Vector3 horizontalDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
                if (horizontalDirection.sqrMagnitude < 0.001f)
                {
                    horizontalDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
                }

                direction = (horizontalDirection.normalized + Vector3.up * 2f).normalized;
            }

            // Rotate the flock member toward its desired direction
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                    Mathf.Max(0f, flockManager.rotationSpeed) * Time.deltaTime);
            }
            
            
            // Move the flock member
            speed = Mathf.MoveTowards(speed, targetSpeed,
                Mathf.Max(0f, flockManager.speedChangeRate) * Time.deltaTime);
            transform.position += transform.forward * (speed * Time.deltaTime);
        }

        // Coroutine that updates the flock member's direction and speed
        private IEnumerator Flocking()
        {
            float updateInterval = flockManager.updateInterval;
            yield return new WaitForSeconds(Random.Range(0f, updateInterval));

            while (enabled)
            {
                UpdateDirection();
                targetSpeed = Random.Range(flockManager.minSpeed, flockManager.maxSpeed);
                yield return new WaitForSeconds(updateInterval);
            }
        }

        private void UpdateDirection()
        {
            Flock[] flock = flockManager.Flock;
            if (flock == null || flock.Length == 0)
            {
                return;
            }

            Vector3 cohesion = Vector3.zero;
            Vector3 alignment = Vector3.zero;
            Vector3 separation = Vector3.zero;
            int neighbourCount = 0;
            
            // Working with neighbour distance squared is more efficient
            float neighbourDistanceSquared = flockManager.neighbourDistance * flockManager.neighbourDistance;

            foreach (Flock other in flock)
            {
                if (other == null || other == this)
                {
                    continue;
                }

                // Calcule distance squared
                Vector3 offset = other.transform.position - transform.position;
                float distanceSquared = offset.sqrMagnitude;
                if (distanceSquared > neighbourDistanceSquared)
                {
                    continue;
                }

                cohesion += other.transform.position;
                alignment += other.direction;
                neighbourCount++;
                
                if (distanceSquared > 0.00001f) // Avoid division by zero
                {
                    separation -= offset / distanceSquared;
                }
            }

            if (neighbourCount > 0)
            {
                cohesion = (cohesion / neighbourCount - transform.position).normalized * flockManager.cohesionWeight;
                alignment = (alignment / neighbourCount).normalized * flockManager.alignmentWeight;
            }

            Vector3 goal = (flockManager.goalPosition - transform.position).normalized * flockManager.goalWeight;
            Vector3 jitter = Random.insideUnitSphere * flockManager.randomJitter;
            Vector3 newDirection = cohesion + alignment + separation * flockManager.separationWeight + goal + jitter;
            if (newDirection.sqrMagnitude > 0.001f)
            {
                direction = newDirection.normalized;
            }
        }

        private bool IsNearFloor()
        {
            if (transform.position.y <= flockManager.floorHeight)
            {
                return true;
            }

            float avoidDistance = Mathf.Max(0f, flockManager.floorAvoidDistance);
            return Physics.Raycast(transform.position, Vector3.down, avoidDistance,
                       flockManager.groundLayer);
        }
    }
}
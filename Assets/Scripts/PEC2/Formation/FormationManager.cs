using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.PEC2.Formation
{
    public class FormationManager : MonoBehaviour
    {
        [SerializeField] private GameObject unitPrefab;
        [SerializeField, Range(0,100)] private int numberOfUnits;
        [SerializeField] private GameObject leader;
        private NavMeshAgent _leaderAgent;
        private Transform LeaderTransform => leader != null ? leader.transform : transform;

        [SerializeField] private FormationPattern pattern;
        
        private readonly List<GameObject> _units = new List<GameObject>();
        private readonly List<NavMeshAgent> _agents = new List<NavMeshAgent>();
        
        [Header("Units Settings")]
        [SerializeField] private float pathUpdateInterval = 0.1f;
        [SerializeField] private float minDestinationDistance = 0.2f;
        [SerializeField] private float additionalSpeed = 2.0f;
        
        private float _lastPathUpdateTime;
        

        private void Awake()
        {
            if(unitPrefab == null)
            {
                Debug.LogWarning("Unit prefab is missing");
                this.enabled = false;
                return;
            }

            if (pattern == null)
            {
                Debug.LogWarning("Pattern is missing");
                this.enabled = false;
                return;
            }
            if (leader == null)
            {
                Debug.LogWarning("Leader is missing");
                this.enabled = false;
                return;
            }
            if (numberOfUnits <= 0)
            {
                Debug.LogWarning("Number of units must be greater than zero");
                this.enabled = false;
                return;
            }
            
            _leaderAgent = leader.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent) ? agent : null;
            if (_leaderAgent == null)
            {
                Debug.LogWarning("Leader does not have a NavMeshAgent component");
                this.enabled = false;
                return;
            }

            pattern = Instantiate(pattern);
        }

        
        private void Start()
        {
            _lastPathUpdateTime = Time.time;
            FillFormation();
        }

        private void FillFormation()
        {
            pattern.RebuildFormation(numberOfUnits);
            Vector3 origin = LeaderTransform.position;
            Quaternion rotation = LeaderTransform.rotation;
            
            Debug.Log("Filling Formation.");
            foreach (Vector3 spot in pattern.Spots)
            {
                Vector3 spawnPosition = origin + rotation * spot;
                GameObject unit = Instantiate(unitPrefab, spawnPosition, rotation);
                _units.Add(unit);

                NavMeshAgent agent = unit.GetComponent<NavMeshAgent>();
                if (agent == null)
                {
                    Debug.LogWarning($"Unit {unit.name} has no {nameof(NavMeshAgent)}.");
                }
                _agents.Add(agent);
            }
        }

        private void Update()
        {
            if (Time.time - _lastPathUpdateTime > pathUpdateInterval)
            {
                _lastPathUpdateTime = Time.time;
                UpdateAgentDestinations();
            }
        }

        private void UpdateAgentDestinations()
        {
            // Update agents destinations and velocities should be set to the leader's velocity plus an additional velocity
            
            Vector3 leaderPosition = LeaderTransform.position;
            Quaternion leaderRotation = LeaderTransform.rotation;
            float minSqrtDistance = minDestinationDistance * minDestinationDistance;
            
            // Leader speed may change depending on the leader current state (patrolling, flee)
            float speed = _leaderAgent.speed + additionalSpeed;
            
            for (int i = 0; i < _agents.Count; i++)
            {
                NavMeshAgent agent = _agents[i];
                agent.speed = speed;
                
                Vector3 destination = leaderPosition + leaderRotation * pattern.GetSpot(i);
                if ((agent.destination - destination).sqrMagnitude < minSqrtDistance)
                {
                    continue;
                }

                agent.SetDestination(destination);
            }
        }
    }
}
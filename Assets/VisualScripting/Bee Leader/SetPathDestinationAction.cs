using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetPathDestination", story: "[Agent] moves to [target] of [position]", category: "Action", id: "09de3572f536919460306e5cddbeddbe")]
public partial class SetPathDestinationAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<Vector3> Position;

    [Tooltip("Minimum distance change before calling SetDestination again.")]
    public float RepathThreshold = 0.25f;

    [Tooltip("Max distance used to snap target/position onto the NavMesh.")]
    public float NavMeshSampleRadius = 2.0f;

    private Vector3 _lastDestination;
    private bool _hasLastDestination;

    protected override Status OnStart()
    {
        _hasLastDestination = false;

        if (Agent?.Value == null || !Agent.Value.isActiveAndEnabled || !Agent.Value.isOnNavMesh)
            return Status.Failure;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        NavMeshAgent agent = Agent?.Value;
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return Status.Failure;

        Vector3 desiredPosition;
        if (Target?.Value != null)
        {
            desiredPosition = Target.Value.transform.position;
        }
        else if (Position != null && Position.Value != Vector3.zero)
        {
            desiredPosition = Position.Value;
        }
        else
        {
            return Status.Failure;
        }

        if (NavMesh.SamplePosition(desiredPosition, out NavMeshHit hit, NavMeshSampleRadius, agent.areaMask))
        {
            desiredPosition = hit.position;
        }

        float thresholdSq = RepathThreshold * RepathThreshold;
        bool shouldUpdatePath = !_hasLastDestination ||
                                (desiredPosition - _lastDestination).sqrMagnitude >= thresholdSq;

        if (shouldUpdatePath)
        {
            if (!agent.SetDestination(desiredPosition))
                return Status.Failure;

            _lastDestination = desiredPosition;
            _hasLastDestination = true;
        }

        // Return Status.Running so a parallel decision branch can keep evaluating
        // distance/isPursuing each tick without getting stuck waiting for arrival.
        return Status.Running;
    }

    protected override void OnEnd()
    {
        _hasLastDestination = false;
    }
}


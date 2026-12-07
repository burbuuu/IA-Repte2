using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetNewWanderDestination", story: "Set [wanderTarget] around [center] and radius [radius]", category: "Action", id: "d16e979d7ce93349df0cc7412f4acc55")]
public partial class SetNewWanderDestinationAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> WanderTarget;
    [SerializeReference] public BlackboardVariable<GameObject> Center;
    [SerializeReference] public BlackboardVariable<float> Radius;
    protected override Status OnStart()
    {
        WanderTarget.Value = Center.Value.transform.position + UnityEngine.Random.insideUnitSphere * Radius.Value;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}


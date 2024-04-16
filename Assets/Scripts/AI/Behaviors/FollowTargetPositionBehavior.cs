using UnityEngine;
using UnityEngine.AI;

public class FollowTargetPositionBehavior : UtilityBehavior
{
    private Unit unit;
    private NavMeshAgent navMeshAgent;
    private IsFarToSquadTargetPositionConsideration isFarToSquadTargetPosition;

    public override void Start()
    {
        base.Start();
        unit = GetComponent<Unit>();
        navMeshAgent = GetComponent<NavMeshAgent>();

        isFarToSquadTargetPosition = gameObject.AddComponent<IsFarToSquadTargetPositionConsideration>();
        isFarToSquadTargetPosition.unit = unit;

        Considerations.Add(isFarToSquadTargetPosition);
    }

    public override void UpdateBehavior()
    {
        if (unit.currentSquad != null && unit.squadFormationPos.HasValue)
        {
            navMeshAgent.SetDestination(unit.squadFormationPos.Value);
        }
    }
}

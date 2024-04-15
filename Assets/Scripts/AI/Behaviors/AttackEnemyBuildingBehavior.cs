using UnityEngine;
using UnityEngine.AI;

public class AttackEnemyBuildingBehavior : UtilityBehavior
{
    private Unit unit;
    private NavMeshAgent navMeshAgent;
    private IsApproachAttackConsideration isApproachAttack;
    private IsNearToSquadTargetPositionConsideration isNearToSquadTargetPosition;

    public override void Start()
    {
        base.Start();
        unit = GetComponent<Unit>();
        navMeshAgent = unit.GetComponent<NavMeshAgent>();

        isApproachAttack = gameObject.AddComponent<IsApproachAttackConsideration>();
        isNearToSquadTargetPosition = gameObject.AddComponent<IsNearToSquadTargetPositionConsideration>();

        isApproachAttack.unit = unit;
        isNearToSquadTargetPosition.unit = unit;

        Considerations.Add(isApproachAttack);
        Considerations.Add(isNearToSquadTargetPosition);
    }

    public override void UpdateBehavior()
    {

        TargetBuilding nearestBuilding = FindNearestEnemyBuilding();
        Factory nearestFactory = FindNearestEnemyFactory();


        float distanceToBuilding = nearestBuilding != null ? Vector3.Distance(unit.transform.position, nearestBuilding.transform.position) : float.MaxValue;
        float distanceToFactory = nearestFactory != null ? Vector3.Distance(unit.transform.position, nearestFactory.transform.position) : float.MaxValue;

        if (distanceToBuilding <= distanceToFactory && nearestBuilding != null)
        {
            if (unit.CanCapture(nearestBuilding))
                unit.SetCaptureTarget(nearestBuilding);
            else
                unit.SetTargetPos(nearestBuilding.transform.position);
        }
        else if (nearestFactory != null)
        {
            if (unit.CanAttack(nearestFactory))
                unit.SetAttackTarget(nearestFactory);
            else
                unit.SetTargetPos(nearestFactory.transform.position);
        }
    }

    private TargetBuilding FindNearestEnemyBuilding()
    {
        float minDistance = float.MaxValue;
        TargetBuilding nearestBuilding = null;

        foreach (var building in CurrentStateManager.Instance.visiblePlayerTower)
        {
            if (building.GetTeam() != unit.GetTeam())
            {
                float distance = Vector3.Distance(unit.transform.position, building.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestBuilding = building;
                }
            }
        }

        return nearestBuilding;
    }

    private Factory FindNearestEnemyFactory()
    {
        float minDistance = float.MaxValue;
        Factory nearestFactory = null;

        foreach (var factory in CurrentStateManager.Instance.visiblePlayerFactory)
        {
            if (factory.GetTeam() != unit.GetTeam())
            {
                float distance = Vector3.Distance(unit.transform.position, factory.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestFactory = factory;
                }
            }
        }

        return nearestFactory;
    }
}
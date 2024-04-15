using UnityEngine;
using UnityEngine.AI;

public class RetreatBehavior : UtilityBehavior
{
    private Unit unit;
    private NavMeshAgent navMeshAgent;
    IsCautiousConsideration isCautiousConsideration;
    IsEnemyNearConsideration isEnemyNearConsideration;
    LowHPConsideration lowHPConsideration;

    public override void Start()
    {
        base.Start();
        unit = GetComponent<Unit>();
        navMeshAgent = unit.GetComponent<NavMeshAgent>();

        isCautiousConsideration = gameObject.AddComponent<IsCautiousConsideration>();
        isEnemyNearConsideration = gameObject.AddComponent<IsEnemyNearConsideration>();
        lowHPConsideration = gameObject.AddComponent<LowHPConsideration>();

        isCautiousConsideration.unit = unit;
        isEnemyNearConsideration.unit = unit;
        lowHPConsideration.unit = unit;


        Considerations.Add(isCautiousConsideration);
        Considerations.Add(isEnemyNearConsideration);
        Considerations.Add(lowHPConsideration);
    }

    public override void UpdateBehavior()
    {
        float weight = GetWeight();
        if (weight > 0) 
        {
            Vector3 retreatDirection = (unit.transform.position - isEnemyNearConsideration.ClosestEnemy.transform.position).normalized;
            Vector3 retreatPosition = unit.transform.position + retreatDirection * 10; 
            unit.SetTargetPos(retreatPosition);
        }
    }


}

using UnityEngine;
using UnityEngine.AI;

public class RepairBehavior : UtilityBehavior
{
    private Unit unit;
    private NavMeshAgent navMeshAgent;
    private HealthFactoriesConsideration healthFactoriesConsideration;

    public override void Start()
    {
        base.Start();
        unit = GetComponent<Unit>();
        navMeshAgent = GetComponent<NavMeshAgent>();

        healthFactoriesConsideration = gameObject.AddComponent<HealthFactoriesConsideration>();
        healthFactoriesConsideration.unit = unit;

        Considerations.Add(healthFactoriesConsideration);
    }

    public override void UpdateBehavior()
    {
        BaseEntity mostDamagedFactory = healthFactoriesConsideration.factory;
        if (mostDamagedFactory != null && unit.CanRepair(mostDamagedFactory))
            unit.StartRepairing(mostDamagedFactory);
        else
            unit.SetTargetPos(mostDamagedFactory.transform.position);
    }


}

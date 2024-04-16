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
        BaseEntity mostDamagedFactory = FindMostDamagedFactory();
        if (mostDamagedFactory != null && unit.CanRepair(mostDamagedFactory))
            unit.StartRepairing(mostDamagedFactory);
        else
            unit.SetTargetPos(mostDamagedFactory.transform.position);
    }

    private BaseEntity FindMostDamagedFactory()
    {
        float lowestHealthPercentage = float.MaxValue;
        BaseEntity mostDamagedFactory = null;

        foreach (var factory in CurrentStateManager.Instance.AIFactories)
        {
            if (factory.GetTeam() == unit.GetTeam())
            {
                float currentHealthPercentage = (float)factory.HP / factory.GetFactoryData.MaxHP;
                if (currentHealthPercentage < lowestHealthPercentage && currentHealthPercentage < 1.0f) 
                {
                    lowestHealthPercentage = currentHealthPercentage;
                    mostDamagedFactory = factory;
                }
            }
        }
        return mostDamagedFactory;
    }
}

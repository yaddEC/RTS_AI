using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class HealthFactoriesConsideration : MonoBehaviour, IConsideration
{
    public Unit unit;
    public Factory factory; 
    public float EvaluateRank()
    {
        return 1;  
    }

    public float EvaluateBonus()
    {
         factory = FindMostDamagedFactory() as Factory;

        if (factory == null)
            return 0;

        return Mathf.Exp(-5 * (1 - factory.HP / factory.GetFactoryData.MaxHP)); 
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus() > 0 ? 1 : 0;  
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

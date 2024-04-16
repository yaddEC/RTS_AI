using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class HealthFactoriesConsideration : MonoBehaviour, IConsideration
{
    public Unit unit;

    public float EvaluateRank()
    {
        return 1;  
    }

    public float EvaluateBonus()
    {
        
        var factories = CurrentStateManager.Instance.AIFactories.Where(f => f.HP < f.GetFactoryData.MaxHP).ToList();


        float lowestHealthPercentage = factories.Min(f => (float)f.HP / f.GetFactoryData.MaxHP);
        return Mathf.Exp(-5 * (1 - lowestHealthPercentage)); 
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus() > 0 ? 1 : 0;  
    }
}

using UnityEngine;

public class IsCautiousConsideration :MonoBehaviour, IConsideration
{
    public Unit unit;

    public IsCautiousConsideration(Unit unit)
    {
        this.unit = unit;
    }

    public float EvaluateRank()
    {
        return 1; 
    }

    public float EvaluateBonus()
    {
        bool isCautious = unit.isScout || unit.individualApproach == ApproachType.KITE;
        return isCautious ? 1 : 0;
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus(); 
    }
}

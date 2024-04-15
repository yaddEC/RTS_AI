using UnityEngine;

public class LowHPConsideration :MonoBehaviour, IConsideration
{
    public Unit unit;
    private float threshold; 

    public LowHPConsideration(Unit unit, float threshold = 0.3f) // 30% health
    {
        this.unit = unit;
        this.threshold = threshold;
    }

    public float EvaluateRank()
    {
        return 2; 
    }

    public float EvaluateBonus()
    {
        float hpRatio = (float)unit.HP / unit.GetUnitData.MaxHP;
        return hpRatio < threshold ? 1 : 0; 
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus(); 
    }
}

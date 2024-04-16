using UnityEngine;

public class LowHPConsideration :MonoBehaviour, IConsideration
{
    public Unit unit;
    public float value;


    public LowHPConsideration(Unit unit) 
    {
        this.unit = unit;

    }

    public float EvaluateRank()
    {
        return 2; 
    }

    public float EvaluateBonus()
    {
        float hpRatio = (float)unit.HP / unit.GetUnitData.MaxHP;
        value = hpRatio < 0.7f ? 1 : 0;
        return value;
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus(); 
    }
}

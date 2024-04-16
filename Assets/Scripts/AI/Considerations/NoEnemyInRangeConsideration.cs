using UnityEngine;

public class NoEnemyInRangeConsideration : MonoBehaviour, IConsideration
{
    public Unit unit;
    public float checkRadius = 30f; 
    public NoEnemyInRangeConsideration(Unit unit)
    {
        this.unit = unit;
    }

    public float EvaluateRank()
    {
        return 1; 
    }

    public float EvaluateBonus()
    {
        checkRadius = unit.GetUnitData.AttackDistanceMax; 
        
        foreach (var enemy in CurrentStateManager.Instance.PlayerUnits)
        {
            if (enemy.GetTeam() != unit.GetTeam() && enemy != null)
            {
                float distance = Vector3.Distance(unit.transform.position, enemy.transform.position);
                if (distance <= checkRadius)
                    return 0; 
            }
        }
        return 1; 
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus(); 
    }
}

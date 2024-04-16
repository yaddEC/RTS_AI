using UnityEngine;

public class IsEnemyNearConsideration : MonoBehaviour, IConsideration
{
    public Unit unit;
    public float value;

    public Unit ClosestEnemy { get; private set; } 

    public IsEnemyNearConsideration(Unit unit)
    {
        this.unit = unit;
    }

    public float EvaluateRank()
    {
        return 1; 
    }

    public float EvaluateBonus()
    {
        return 1;
        
    }

    public float EvaluateMultiplier()
    {
        ClosestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (var enemy in CurrentStateManager.Instance.visiblePlayerUnit)
        {
            if (enemy.GetTeam() != unit.GetTeam())
            {
                float distance = (enemy.transform.position - unit.transform.position).magnitude;
                if (distance < closestDistance && distance < enemy.GetUnitData.AttackDistanceMax * 3)
                {
                    ClosestEnemy = enemy;
                    closestDistance = distance;
                }
            }
        }
        value = ClosestEnemy != null ? 1 : 0;
        return value;
    }
}

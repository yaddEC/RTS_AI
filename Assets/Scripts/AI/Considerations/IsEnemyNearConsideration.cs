using UnityEngine;

public class IsEnemyNearConsideration : MonoBehaviour, IConsideration
{
    public Unit unit;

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
        ClosestEnemy = null;
        float closestDistanceSquared = float.MaxValue;

        foreach (var enemy in CurrentStateManager.Instance.PlayerUnits)
        {
            if (enemy.GetTeam() != unit.GetTeam())
            {
                float distanceSquared = (enemy.transform.position - unit.transform.position).sqrMagnitude;
                if (distanceSquared < unit.GetUnitData.AttackDistanceMax * unit.GetUnitData.AttackDistanceMax && distanceSquared < closestDistanceSquared)
                {
                    ClosestEnemy = enemy;
                    closestDistanceSquared = distanceSquared;
                }
            }
        }

        return ClosestEnemy != null ? 1 : 0;
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus(); // Multiplier is 0 if no enemy is near
    }
}

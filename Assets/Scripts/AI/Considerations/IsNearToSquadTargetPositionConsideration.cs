using UnityEngine;

public class IsNearToSquadTargetPositionConsideration : MonoBehaviour, IConsideration
{
    public Unit unit;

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
        if (unit.currentSquad != null && unit.currentSquad.targetPoint.Value != null)
        {
            float distanceToTarget = Vector3.Distance(unit.transform.position, unit.currentSquad.targetPoint.Value);
            return distanceToTarget < unit.GetUnitData.AttackDistanceMax ? 1 : 0;
        }
        return 0;
    }
}
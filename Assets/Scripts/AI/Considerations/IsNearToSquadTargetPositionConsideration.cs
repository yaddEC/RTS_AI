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
        if (unit.currentSquad != null && unit.squadFormationPos != null)
        {
            float distanceToTarget = Vector3.Distance(unit.transform.position, unit.squadFormationPos.Value);
            return distanceToTarget < 15 ? 1 : 0;
        }
        return 0;
    }
}
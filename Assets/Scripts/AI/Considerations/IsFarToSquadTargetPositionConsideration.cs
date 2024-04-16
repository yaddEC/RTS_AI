using UnityEngine;

public class IsFarToSquadTargetPositionConsideration : MonoBehaviour, IConsideration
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
        if (unit.currentSquad != null && unit.squadFormationPos.HasValue)
        {
            float distanceToTarget = Vector3.Distance(unit.transform.position, unit.squadFormationPos.Value);
            return distanceToTarget > 2 ? 1 : 0;  
        }
        return 0;
    }
}

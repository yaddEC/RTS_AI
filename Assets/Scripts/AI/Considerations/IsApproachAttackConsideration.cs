using UnityEngine;

public class IsApproachAttackConsideration : MonoBehaviour, IConsideration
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
        return unit.currentSquad != null && unit.currentSquad.currentApproach == ApproachType.ATTACK ? 1 : 0;
    }
}
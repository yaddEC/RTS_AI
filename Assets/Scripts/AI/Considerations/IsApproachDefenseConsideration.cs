using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsApproachDefenseConsideration : MonoBehaviour, IConsideration
{
    public Unit unit;

    public IsApproachDefenseConsideration(Unit unit)
    {
        this.unit = unit;
    }

    public float EvaluateRank()
    {
        return 1;
    }

    public float EvaluateBonus()
    {

        return unit.currentSquad != null && unit.currentSquad.currentApproach == ApproachType.DEFEND ? 1 : 0;
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus();
    }
}
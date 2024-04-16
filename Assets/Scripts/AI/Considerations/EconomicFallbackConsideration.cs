using UnityEngine;

public class EconomicFallbackConsideration : MonoBehaviour, IConsideration
{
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
        return 1;
    }
}

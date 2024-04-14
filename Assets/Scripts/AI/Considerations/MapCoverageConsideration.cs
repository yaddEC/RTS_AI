using UnityEngine;

public class MapCoverageConsideration : MonoBehaviour,IConsideration
{
    public float value;
    public float EvaluateRank()
    {
            return 1; 
    }

    public float EvaluateBonus()
    {
        float mapSeenPercent = CurrentStateManager.GetMapSeenPercent();
        if (mapSeenPercent < 80)
            value =  1 - (mapSeenPercent / 80);
        else
            value = 0.7f;

        return value;
    }

    public float EvaluateMultiplier()
    {
        return 1;
    }
}

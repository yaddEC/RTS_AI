using UnityEngine;

public class IsEarlyGameConsideration : MonoBehaviour, IConsideration
{
    public float EvaluateRank()
    {
        return 2; 
    }

    public float EvaluateBonus()
    {
        return CurrentStateManager.isEarlyGame() ? 0 : 1; 
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus(); 
    }
}

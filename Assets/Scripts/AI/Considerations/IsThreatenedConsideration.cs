using UnityEngine;

public class IsThreatenedConsideration : MonoBehaviour, IConsideration
{
    public float EvaluateRank()
    {
        return 1; 
    }

    public float EvaluateBonus()
    {
        float totalThreatLevel = 0;
        foreach (var building in CurrentStateManager.Instance.aiTower)
            totalThreatLevel += building.ThreatLevel();
        
        return Mathf.Clamp01(totalThreatLevel / 100); 
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus() > 0 ? 1 : 0; 
    }

}

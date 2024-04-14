using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class UtilityBehavior : MonoBehaviour
{
    public List<IConsideration> Considerations { get; set; } = new List<IConsideration>();

    public  float GetRank()
    {
        float maxRank = float.MinValue;

        foreach (var consideration in Considerations)
            maxRank = Mathf.Max(maxRank, consideration.EvaluateRank());

        return maxRank;
    }

    public float GetWeight()
    {
        float totalBonus = 0;
        float productMultiplier = 1;

        foreach (var consideration in Considerations)
        {
            totalBonus += consideration.EvaluateBonus();
            productMultiplier *= consideration.EvaluateMultiplier();
        }

        return totalBonus * productMultiplier;
    }

    public virtual void Start()
    {
        
    }

    public virtual void Reset()
    {
        
    }

    public virtual void UpdateBehavior()
    {
        
    }

    public virtual void Trigger()
    {
        
    }

    public static UtilityBehavior GetBestBehavior(List<UtilityBehavior> behaviors)
    {
        List<UtilityBehavior> viableBehaviors = behaviors.Where(b => b.GetWeight() > 0).ToList();
        float highestRank = viableBehaviors.Max(b => b.GetRank());
        List<UtilityBehavior> highestRankedBehaviors = viableBehaviors.Where(b => b.GetRank() == highestRank).ToList();
        float highestWeight = highestRankedBehaviors.Max(b => b.GetWeight());
        float cutoffRatio = 0.2f;
        List<UtilityBehavior> finalCandidates = highestRankedBehaviors.Where(b => b.GetWeight() >= highestWeight * cutoffRatio).ToList();
        float totalWeight = finalCandidates.Sum(b => b.GetWeight());
        float randomPoint = Random.value * totalWeight;
        float cumulativeWeight = 0f;

        foreach (var behavior in finalCandidates)
        {
            cumulativeWeight += behavior.GetWeight();
            if (cumulativeWeight >= randomPoint)
                return behavior;
        }

        return null; 
    }
}

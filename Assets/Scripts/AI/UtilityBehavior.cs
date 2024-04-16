using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class UtilityBehavior : MonoBehaviour
{
    public List<IConsideration> Considerations { get; set; } = new List<IConsideration>();

    [SerializeField]
    private float value;

    [SerializeField]
    private float DBproductMultiplier;

    [SerializeField]
    private float DBtotalBonus;
    public float GetRank()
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
        DBtotalBonus = totalBonus;
        DBproductMultiplier = productMultiplier;
        value = totalBonus * productMultiplier;
        return value;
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

        //allies = ally.GetComponents<UtilityBehavior>();
        UtilityBehavior bestBehavior = null;
        float highestRank = float.NegativeInfinity;
        float highestWeight = float.NegativeInfinity;
        float totalWeight = 0;

        foreach (UtilityBehavior behavior in behaviors)
        {
            float currentRank = behavior.GetRank();
            float currentWeight = behavior.GetWeight();

            if (currentWeight > 0)
            {
                totalWeight += currentWeight;

                if (currentRank > highestRank)
                {
                    highestRank = currentRank;
                    highestWeight = currentWeight;
                }
            }
        }

        List<UtilityBehavior> topRankedBehaviors = new List<UtilityBehavior>();
        foreach (UtilityBehavior behavior in behaviors)
        {
            if (behavior.GetRank() == highestRank)
                topRankedBehaviors.Add(behavior);
        }

        float threshold = 0.8f * highestWeight;
        topRankedBehaviors.RemoveAll(b => b.GetWeight() < threshold);


        float randomWeight = UnityEngine.Random.value * totalWeight;
        float accumulatedWeight = 0;

        foreach (UtilityBehavior behavior in topRankedBehaviors)
        {
            accumulatedWeight += behavior.GetWeight();
            if (accumulatedWeight >= randomWeight)
            {
                bestBehavior = behavior;
                break;
            }
        }

        return bestBehavior;
    }
}

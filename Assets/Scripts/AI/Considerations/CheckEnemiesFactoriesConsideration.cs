using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckEnemiesFactoriesConsideration : MonoBehaviour, IConsideration
{

    public float EvaluateRank()
    {
        return 3;
    }

    public float EvaluateBonus()
    {

       return 1;
    }

    public float EvaluateMultiplier()
    {
        if (CurrentStateManager.Instance.visiblePlayerFactory.Count > CurrentStateManager.Instance.AIFactories.Count)
            return 1;
        return  0;
    }
}

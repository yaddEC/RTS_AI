using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckEnemiesFactoriesConsideration : MonoBehaviour, IConsideration
{
    public bool CraftingFactory = false;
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
        if (CurrentStateManager.Instance.visiblePlayerFactory.Count > CurrentStateManager.Instance.AIFactories.Count)
            return CraftingFactory ? 1 : 0;
        return CraftingFactory ? 0 : 1;
    }
}

using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DPSConsideration : MonoBehaviour, IConsideration
{
    public float value = 0;
    //maxValue = 5;
    //minValue = 0.2f;
    public float EvaluateRank()
    {
        return 1;
    }

    public float EvaluateBonus()
    {
        float dpsRatio = CurrentStateManager.Instance.estimated_playerTotalDPS / CurrentStateManager.Instance.aiTotalDPS;
        if (dpsRatio > 1)
        {
            value = Mathf.Clamp01(dpsRatio - 0.8f);
            return value;
        }

        return 0;
    }

    public float EvaluateMultiplier()
    {
        return EvaluateBonus();
    }
}

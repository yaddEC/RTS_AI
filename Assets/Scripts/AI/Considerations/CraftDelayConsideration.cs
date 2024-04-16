using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftDelayConsideration : MonoBehaviour, IConsideration
{
    public float timer = 0;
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
        if (timer <= 0)
            return 0;
        return 1;
    }
    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftDelayConsideration : MonoBehaviour, IConsideration
{
    float timer = 30.0f;
    public bool startTimer = false;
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
        if (startTimer)
            return 0;
        return 1;
    }
    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            startTimer = false;
            timer = 30.0f;
        }
    }
}

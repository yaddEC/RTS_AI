using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftDelayConsideration : MonoBehaviour, IConsideration
{
    float timer;
    public bool startTimer = false;
    public float delayTime = 30.0f;

    public void Start()
    {
        timer = delayTime;
    }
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
        if (!startTimer)
            return;
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            startTimer = false;
            timer = delayTime;
        }
    }
}

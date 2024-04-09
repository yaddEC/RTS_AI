using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StrategyManager : MonoBehaviour
{
    [SerializeField]
    private FogOfWarSystem FOWSystem;

    int ScoutingNeeds = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void ScoutingNeedCalculator()
    {
        float sneed = 0;

        if (CurrentStateManager.isEarlyGame())
            sneed = 3;
        else if (CurrentStateManager.isMidGame())
            sneed = 2;
        else if (CurrentStateManager.isLateGame())
            sneed = 1;

        sneed *= (FOWSystem.MapSeenPercent());

    }
}

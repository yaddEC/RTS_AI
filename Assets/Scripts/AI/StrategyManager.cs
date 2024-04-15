using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class StrategyManager 
{

    public List<UtilityBehavior> behaviors;
    public UtilityBehavior currentBehavior;


    void ScoutingNeedCalculator()
    {
        float sneed = 0;

        if (CurrentStateManager.isEarlyGame())
            sneed = 3;
        else if (CurrentStateManager.isMidGame())
            sneed = 2;
        else if (CurrentStateManager.isLateGame())
            sneed = 1;

        sneed *= (2 - CurrentStateManager.GetMapSeenPercent()/100);
        CurrentStateManager.Instance.ScoutingNeeds = (int)sneed;

    }

    public void ScoutManager(AIController controller)
    {
        ScoutingNeedCalculator(); 

        
        if (CurrentStateManager.Instance.ScoutingNeeds > CurrentStateManager.Instance.ScoutingForce)
        {
            
            if (controller.GetFactoryList.Count > 0 && controller.SelectedFactory == null)
            {
                controller.SelectFactory(controller.GetFactoryList[0]); 
            }

            if (controller.SelectedFactory != null && controller.TotalBuildPoints >= controller.SelectedFactory.GetUnitCost(controller.trooperMenuIndex))
            {
                bool success = controller.RequestUnitBuild(controller.trooperMenuIndex,true);
                if (success)
                {
                    CurrentStateManager.Instance.ScoutingForce += 1; 
                    Debug.Log("scout spawned :D");
                }
                else
                {
                    Debug.Log("couldnt spawn scout D:");
                }
            }
        }
    }

    public void Update(AIController controller)
    {
        ScoutManager(controller);
    }



}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum StrategyBehavior
{
    EAgressive,
    EDefensive,
    EEconomic
};

[Serializable]
public class StrategyManager : MonoBehaviour
{
    Unit _unit;
    List<UtilityBehavior> _behaviors;
    UtilityBehavior _currentBehavior;
    private float CoolDown;

    public StrategyBehavior StrategyState;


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

   void Start()
   {
        //_unit = GetComponent<Unit>();
        //switch(StrategyState)
        //{
        //    case StrategyBehavior.EAgressive:
        //    {
        //        _behaviors.Add(gameObject.AddComponent<AggressiveStrategyBehavior>());
        //    }
        //    break;
        //    case StrategyBehavior.EDefensive:
        //    {
        //        _behaviors.Add(gameObject.AddComponent<DefensiveStrategyBehavior>());
        //    }
        //    break;
        //    case StrategyBehavior.EEconomic:
        //    default:
        //    {
        //        _behaviors.Add(gameObject.AddComponent<EconomicStrategyBehavior>());
        //    }
        //    break;
        //}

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

    public void UpdateStrategy(AIController controller)
    {
        ScoutManager(controller);

        //CoolDown -= Time.deltaTime;
        //if(CoolDown <= 0.0f)
        //{
        //    UtilityBehavior bestBehaviour = UtilityBehavior.GetBestBehavior(_behaviors);

        //    if (_currentBehavior != bestBehaviour)
        //    {
        //        _currentBehavior = bestBehaviour;

        //        _currentBehavior.Reset();
        //    }

        //    CoolDown = 3.0f;
        //}
        //_currentBehavior.UpdateBehavior();
    }



}

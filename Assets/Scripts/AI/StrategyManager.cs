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

    public AnimationCurve curve;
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

    private void Awake()
    {
        _behaviors = new List<UtilityBehavior>();
    }

    void Start()
   {
        _unit = GetComponent<Unit>();
        _behaviors.Add(gameObject.AddComponent<AggressiveBehavior>());
        _behaviors.Add(gameObject.AddComponent<DefensiveBehavior>());
        _behaviors.Add(gameObject.AddComponent<EconomicBehavior>());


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

        CoolDown -= Time.deltaTime;
        if(CoolDown <= 0.0f)
        {
          UtilityBehavior bestBehaviour = UtilityBehavior.GetBestBehavior(_behaviors);

              if (_currentBehavior != bestBehaviour && bestBehaviour != null )
              {
                  _currentBehavior = bestBehaviour;

                  _currentBehavior.Reset();
               }

               CoolDown = 30.0f;
        }
        if(_currentBehavior!=null)
            _currentBehavior.UpdateBehavior();
    }



}

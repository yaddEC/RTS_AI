using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


// creation d'unite + bat et assigniation au squad
//assigniation des objectif des squads + def position action
[Serializable]
public class TacticManager
{
    [SerializeField]
    List<Squad> squads;
    List<UtilityBehavior> behaviors;
    UtilityBehavior currentBehavior;
    [SerializeField]
    GameObject squadsGM;
    //temp

    AIController controller;

    bool IsInit = false;
    [SerializeField]
    Squad currentSquad;
    //temp
    public TacticManager(AIController aIController) 
    {
        squads = new List<Squad>();
        controller = aIController;
    }

    public void SetController(AIController aiController) { controller = aiController; }
    public void Init(AIController AiController)
    {
        controller = AiController;
        int nbUnits = 0;
        while (nbUnits < 6)
        {
            if (controller.GetFactoryList.Count > 0 && controller.SelectedFactory == null)
            {
                controller.SelectFactory(controller.GetFactoryList[0]);
            }

            if (controller.SelectedFactory != null && controller.TotalBuildPoints >= controller.SelectedFactory.GetUnitCost(0))
            {
                bool success = controller.RequestUnitBuild(0);
                if (success)
                {
                    nbUnits++;
                    Debug.Log("scout spawned :D");
                }
                else
                {
                    Debug.Log("couldnt spawn scout D:");
                }
            }
        }
        currentSquad = controller.gameObject.AddComponent<Squad>();
        
        //for (int i = 0; i < 3; i++)
        //{
        //    squads.Add(new Squad());
        //}

        //nbUnits = 0;
        //int formationID = 0;
        //List<Unit> units = new List<Unit>();
        //foreach (Unit unit in controller.UnitList)
        //{
        //    units.Add(unit);
        //    nbUnits++;
        //    if (nbUnits == 6)
        //    {
        //        squads[formationID].SetUnitsList(units);
        //        squads[formationID].SetCurrentFormation((Formation)formationID);
        //        nbUnits = 0;
        //        units.Clear();
        //        formationID ++;
        //    }
        //}

    }


    public void Update()
    {
        if (!IsInit) 
        {
            if (controller.UnitList.Count == 6)
            {
                currentSquad.SetUnitsList(controller.UnitList);
                IsInit = true;
            }
            else
            {
                Debug.Log(controller.UnitList.Count);
                return;
            }
        }
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit raycastInfo;
        int floorMask = 1 << LayerMask.NameToLayer("Floor");

        if(Input.GetKeyDown(KeyCode.Z)) { currentSquad.SetCurrentFormation(Formation.DEFEND); }
        else if(Input.GetKeyDown(KeyCode.X)) { currentSquad.SetCurrentFormation(Formation.ATTACK); }
        else if (Input.GetKeyDown(KeyCode.C)) { currentSquad.SetCurrentFormation(Formation.KITE); }

        if (Physics.Raycast(ray, out raycastInfo, Mathf.Infinity, floorMask) && Input.GetMouseButtonUp(1))
        {
            if (currentSquad != null) 
            {
                currentSquad.SetTargetPos(raycastInfo.point);
            }
        }

    }

}

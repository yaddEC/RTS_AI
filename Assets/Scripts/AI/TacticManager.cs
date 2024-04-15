using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


// creation d'unite + bat et assigniation au squad
// assigniation des objectif des squads + def position action
public class TacticManager : MonoBehaviour 
{
    [SerializeField]
    List<Squad> squads;
    [SerializeField]
    List<UtilityBehavior> behaviors;
    [SerializeField]
    UtilityBehavior currentBehavior;
    [SerializeField]
    GameObject squadsGM;
    private float behaviorCheckInterval = 3.0f;
    private float timeSinceLastCheck = 0.0f;
    //temp

    AIController controller;

    bool IsInit = false;    
    [SerializeField]
    Squad currentSquad;
    //temp
    public void Start()
    {
        squads = new List<Squad>();
        behaviors = new List<UtilityBehavior>();
        currentBehavior = null;
        behaviors.Add(gameObject.AddComponent<NothingBehaviour>());
        behaviors.Add(gameObject.AddComponent<CreateUnitBehaviour>());
    }

    public void SetController(AIController aiController) { controller = aiController; }
    public void Init(AIController AiController)
    {
        controller = AiController;
        
        currentSquad = controller.gameObject.AddComponent<Squad>();
    }


    public void UpdateTacticManager()
    {
        timeSinceLastCheck += Time.deltaTime;
        if (timeSinceLastCheck >= behaviorCheckInterval)
        {
            currentBehavior = UtilityBehavior.GetBestBehavior(behaviors);
            timeSinceLastCheck = 0.0f;
        }

        if (currentBehavior != null)
            currentBehavior.UpdateBehavior();
    }

}

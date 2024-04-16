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
    GameObject squadsGM;
    [SerializeField]
    public List<Squad> squads;

    List<UtilityBehavior> behaviors;
    [SerializeField]
    UtilityBehavior currentBehavior;

    public List<Vector3?> targetPos;
    private float behaviorCheckInterval = 3.0f;
    private float timeSinceLastCheck = 0.0f;

    private int AddedUnitID = 5;

    public void Start()
    {
        squads = new List<Squad>();
        targetPos = new List<Vector3?>();
        for (int i = 0; i < 5; i++)
        {
            squads.Add(squadsGM.AddComponent<Squad>());
            squads[i].squadID = i;
            targetPos.Add(null);
        }
        behaviors = new List<UtilityBehavior>();
        currentBehavior = null;
        behaviors.Add(gameObject.AddComponent<NothingBehaviour>());
        behaviors.Add(gameObject.AddComponent<CreateUnitBehaviour>());
        behaviors.Add(gameObject.AddComponent<DelegateMissionBehaviour>());
        behaviors.Add(gameObject.AddComponent<BuildFactoryBehaviour>());
    }


    public void UpdateTacticManager()
    {
        UpdateSquadsUnits();
        timeSinceLastCheck += Time.deltaTime;
        if (timeSinceLastCheck >= behaviorCheckInterval)
        {
            currentBehavior = UtilityBehavior.GetBestBehavior(behaviors);
            timeSinceLastCheck = 0.0f;
        }

        if (currentBehavior != null)
            currentBehavior.UpdateBehavior();
    }

    private void UpdateSquadsUnits()
    {
        if (CurrentStateManager.Instance.AIUnits.Count <= AddedUnitID)
            return;

        Squad squad = GetBestSquad();
        squad.AddUnit(CurrentStateManager.Instance.AIUnits[AddedUnitID]);
        squads[squad.squadID].GetLastUnit().currentSquad = squads[squad.squadID];
        CurrentStateManager.Instance.AIUnits[AddedUnitID].currentSquad = squad;
        AddedUnitID++;
    }

    private Squad GetBestSquad()
    {
        Squad squadSelect = squads[0];
        for (int i = 1; i < squads.Count; i++)
        {
            if (squadSelect.unitsCount > squads[i].unitsCount)
            {
                squadSelect = squads[i];
            }
        }
        return squadSelect;
    }
}

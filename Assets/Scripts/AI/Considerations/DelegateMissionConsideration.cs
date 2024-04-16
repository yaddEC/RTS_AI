using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelegateMissionConsideration : MonoBehaviour, IConsideration
{
    public float EvaluateRank()
    {
        return 2;
    }

    public float EvaluateBonus()
    {
        return 1;
    }

    public float EvaluateMultiplier()
    {
        AIController controller = GameServices.GetControllerByTeam(ETeam.Red) as AIController;
        foreach (Squad squad in controller.tacticManager.squads)
        {
            if (!squad.hasMission)
                return 1;
        }
        return 0;
    }
}

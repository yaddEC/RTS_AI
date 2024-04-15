using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AggressiveStrategyBehavior : UtilityBehavior
{
    Unit unit;
    public int DPSRatioConsideration;
    public float MapDominanceConsideration; //Notre influence dans la map par rapport a l'ennemi
    float CoolDown = 0.0f;
    public override void Start()
    {
        unit = GetComponent<Unit>();
        DPSRatioConsideration = unit.GetUnitData.DPS;

    }

    public override void Reset()
    {

    }

    public override void UpdateBehavior()
    {

    }

    public override void Trigger()
    {

    }
}

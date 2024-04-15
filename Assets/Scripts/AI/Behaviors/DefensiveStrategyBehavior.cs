using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefensiveStrategyBehavior : MonoBehaviour
{
    Unit unit;
    float MapDominanceConsideration; //Notre influence dans la map par rapport a l'ennemi
    private float CoolDown = 0.0f;
    public virtual void Start()
    {
        unit = GetComponent<Unit>();
        CoolDown += Time.deltaTime;
    }

    public virtual void Reset()
    {

    }

    public virtual void UpdateBehavior()
    {


    }

    public virtual void Trigger()
    {

    }
}

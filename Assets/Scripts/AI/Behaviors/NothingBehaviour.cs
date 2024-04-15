using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NothingBehaviour : UtilityBehavior
{
    NotConsideration nothing;
    public override void Start()
    {
        nothing = gameObject.AddComponent<NotConsideration>();

        Considerations.Add(nothing);
    }
    public override void UpdateBehavior()
    {
        
    }
}

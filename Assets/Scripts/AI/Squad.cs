using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Formation
{
    ATTACK,
    DEFEND,
    SCOUT,
    KITE
}
public class Squad : MonoBehaviour
{
    public List<Unit> Units;
    public List<UtilityBehavior> behaviors;
    public UtilityBehavior currentBehavior;
    public Formation currentFormation;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }




}

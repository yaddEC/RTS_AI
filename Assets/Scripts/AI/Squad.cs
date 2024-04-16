using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Services.Analytics.Internal;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
public enum ApproachType
{
    ATTACK,
    DEFEND,
}

public class Squad : MonoBehaviour
{
    public int squadID;
    [SerializeField]
    private List<Unit> Units;
    public int unitsCount { get { return Units.Count;} }
    private List<UtilityBehavior> behaviors;
    private UtilityBehavior currentBehavior;
    public ApproachType currentApproach;
    public Vector3? targetPoint;

    public float timer = 60.0f;
    public bool hasMission = false;

    // Start is called before the first frame update
    void Start()
    {
        Units = new List<Unit>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if (hasMission)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
                hasMission = false;
            return;
        }
        if (Units.Count <= 0)
            return;

        if (targetPoint == null)
            return;
        List<Vector3> pos = new List<Vector3>();
        switch (currentApproach)
        {
            case ApproachType.DEFEND:
                pos = CircleFormation();
                break;
            case ApproachType.ATTACK: 
                pos = LineFormation();
                break;
        }
        if (Units.Count <= pos.Count)
        {
            for (int i = 0; i < Units.Count; i++)
                Units[i].squadFormationPos = pos[i];
        }
        targetPoint = null;

    }



    private List<Vector3> CircleFormation()
    {
        List<Vector3> pos = new List<Vector3>();

        //float agentSpacing = 1.5f;
        //float perimeter    = agentSpacing * _agentDesiredPositions.Count;
        //float radius       = perimeter / (2 * Mathf.PI);

        float angleStep    = 360f / Units.Count;
        float currentAngle = 0;

        for (int i = 0; i < Units.Count; i++)
        {
            Vector3 offset = new Vector3(Mathf.Sin(currentAngle * Mathf.Deg2Rad), 0, Mathf.Cos(currentAngle * Mathf.Deg2Rad)) * 10.0f;
            pos.Add(targetPoint.Value + offset);
            currentAngle += angleStep;
        }
        return pos;
    }
    private List<Vector3> TriangleFormation()
    {
        List<Vector3> pos = new List<Vector3>();
        return pos;
    }

    private List<Vector3> LineFormation()
    {
        List<Vector3> pos = new List<Vector3>();
        float agentSpacing = 5f;
        Vector3 lineDirection = new Vector3();
        lineDirection = targetPoint.Value - Units[0].transform.position;
        lineDirection = Vector3.Cross(lineDirection, Vector3.up).normalized;
        pos.Add(targetPoint.Value);
        bool isLeft = true;
        int offset = 1;
        for (int i = 0; i < Units.Count-1; i++)
        {
            if (isLeft)
            {
                pos.Add(targetPoint.Value + lineDirection * (offset * agentSpacing));
                isLeft = false;
            }
            else
            {
                pos.Add(targetPoint.Value + lineDirection * (offset * agentSpacing) * -1);
                isLeft = true;
                offset++;
            }
        }
        return pos;
    }
    public void SetUnitsList(List<Unit>units) 
    { 
        foreach(Unit unit in units)
            Units.Add(unit);
    }

    public void AddUnit(Unit unit) { Units.Add(unit); }
    public void RemoveUnit(Unit unit) { Units.Remove(unit); }
    public void SetCurrentFormation(ApproachType approach) { currentApproach = approach; }

    public void SetTargetPos(Vector3 pos) { targetPoint = pos; }
    public void SetTargetPos(Vector3? pos) { targetPoint = pos; }

    public Unit GetLastUnit() { return Units.Last(); }  


}

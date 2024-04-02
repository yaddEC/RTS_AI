using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class UIMapSelector : MonoBehaviour
{
    private int UILayer;
    private RectTransform _transform;
    private RawImage _selector;
    private Vector3 _startPosition;
    private Vector3 _offset;


    private void Awake()
    {
        UILayer = LayerMask.NameToLayer("UI");
        _transform = GetComponent<RectTransform>();
        _selector = GetComponent<RawImage>();
        _offset = new Vector3(300, 300);
    }

    private void Update()
    {

        //print(IsPointerOvelUIElement() ? "Over MinimapRender" : "Not over MinimapRender");

    }

    public bool IsPointerOvelUIElement()
    {
        return IsPointerOvelUIElement(GetEventSystemRaycastResults());
    }

    private bool IsPointerOvelUIElement(List<RaycastResult> eventSystemResults)
    {
        for(int i = 0; i < eventSystemResults.Count; i++)
        {
            RaycastResult result = eventSystemResults[i];
            if(result.gameObject.layer == UILayer && result.gameObject.name == "MinimapRender")
            {
                return true;
            }
        }

        return false;
    }

    static List<RaycastResult> GetEventSystemRaycastResults()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results;
    }
}

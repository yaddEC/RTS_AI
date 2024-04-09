using UnityEngine;
using UnityEngine.EventSystems;

public class MinimapMovment : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Camera mainCamera;
    public RectTransform minimapRectTransform;
    private bool isDragging = false;
    private float panLimitX = 222f;
    private float panLimitZ = 222f;


    void Update()
    {
        if (isDragging)
        {
            MoveCameraToMinimapPoint(Input.mousePosition);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        MoveCameraToMinimapPoint(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
    }


    private void MoveCameraToMinimapPoint(Vector2 screenPosition)
    {

        RectTransformUtility.ScreenPointToLocalPointInRectangle(minimapRectTransform, screenPosition, null, out Vector2 localPoint);
        Vector2 normalizedPoint = Rect.PointToNormalized(minimapRectTransform.rect, localPoint);


        Vector3 targetPosition = new Vector3(normalizedPoint.x * 512, mainCamera.transform.position.y, normalizedPoint.y * 512);

        if (targetPosition.x > 460 - mainCamera.orthographicSize || targetPosition.x < 40 + mainCamera.orthographicSize || targetPosition.z > 480 - mainCamera.orthographicSize || targetPosition.z < 20+ mainCamera.orthographicSize) { return; }
        mainCamera.transform.position = targetPosition;
    }
}

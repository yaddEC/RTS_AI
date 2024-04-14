using UnityEngine.UI;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [SerializeField] private float _borderSize = 1.0f;
    [SerializeField] private float _panSpeed = 10.0f;
    [SerializeField] private Vector2 _panLimit = new Vector2(30.0f, 100.0f);

    [SerializeField] private float _scrollSpeed = 1000.0f;
    [SerializeField] private Vector2 _scrollLimit = new Vector2(50.0f, 100.0f);

    private Vector3 _velocity = Vector3.zero; 
    private float _smoothTime = 0.2f;

    private Vector3 _initialPosition = Vector3.zero;
    private Camera _camera = null;



    [SerializeField] private bool _disableCameraMovement = false;
    private void Start()
    {
        _disableCameraMovement = false;
        _initialPosition = new Vector3(248.0f, 100.0f,248.0f);
        _camera = GetComponent<Camera>();
    }

    private void Update()
    {
        if (_disableCameraMovement)
        {
#if UNITY_EDITOR
            return;
#endif
        }
        UpdateZoom();
        UpdatePan();
    }

    private void UpdateZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        scroll = scroll * _scrollSpeed * Time.deltaTime;
        float newSize = Mathf.Clamp(_camera.orthographicSize - scroll, _scrollLimit.x, _scrollLimit.y);

        float sizeDifference = newSize - _camera.orthographicSize;
        _camera.orthographicSize = newSize;

        AdjustCameraPosition(sizeDifference);
    }

    private void AdjustCameraPosition(float sizeDifference)
    {
        Vector3 position = transform.position;

        float verticalExtent = _camera.orthographicSize;
        float horizontalExtent = verticalExtent * Screen.width / Screen.height;

        float minX = _initialPosition.x - (_panLimit.x - horizontalExtent);
        float maxX = _initialPosition.x + (_panLimit.x - horizontalExtent);
        float minZ = _initialPosition.z - (_panLimit.y - verticalExtent);
        float maxZ = _initialPosition.z + (_panLimit.y - verticalExtent);

        Vector3 targetPosition = new Vector3(
            Mathf.Clamp(position.x, minX, maxX),
            position.y, 
            Mathf.Clamp(position.z, minZ, maxZ)
        );

       
        transform.position = Vector3.SmoothDamp(position, targetPosition, ref _velocity, _smoothTime);
    }


    private void UpdatePan()
    {
        Vector3 position = transform.position;

     
        if (Input.mousePosition.y >= Screen.height - _borderSize)
        {
            position.z += _panSpeed * Time.deltaTime;
        }
        if (Input.mousePosition.y <= _borderSize)
        {
            position.z -= _panSpeed * Time.deltaTime;
        }
        if (Input.mousePosition.x >= Screen.width - _borderSize)
        {
            position.x += _panSpeed * Time.deltaTime;
        }
        if (Input.mousePosition.x <= _borderSize)
        {
            position.x -= _panSpeed * Time.deltaTime;
        }


        if (position == transform.position)
        {
            return;
        }


        position.x = Mathf.Clamp(position.x, -_panLimit.x + _initialPosition.x, _panLimit.x + _initialPosition.x);
        position.z = Mathf.Clamp(position.z, -_panLimit.y + _initialPosition.z, _panLimit.y + _initialPosition.z);


        transform.position = position;
    }
    void OnDrawGizmosSelected()
    {
        // Draw a box around the intended pan limits
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(_initialPosition.x - _panLimit.x, 0, _initialPosition.z - _panLimit.y), new Vector3(_initialPosition.x + _panLimit.x, 0, _initialPosition.z - _panLimit.y));
        Gizmos.DrawLine(new Vector3(_initialPosition.x + _panLimit.x, 0, _initialPosition.z - _panLimit.y), new Vector3(_initialPosition.x + _panLimit.x, 0, _initialPosition.z + _panLimit.y));
        Gizmos.DrawLine(new Vector3(_initialPosition.x + _panLimit.x, 0, _initialPosition.z + _panLimit.y), new Vector3(_initialPosition.x - _panLimit.x, 0, _initialPosition.z + _panLimit.y));
        Gizmos.DrawLine(new Vector3(_initialPosition.x - _panLimit.x, 0, _initialPosition.z + _panLimit.y), new Vector3(_initialPosition.x - _panLimit.x, 0, _initialPosition.z - _panLimit.y));
    }
}


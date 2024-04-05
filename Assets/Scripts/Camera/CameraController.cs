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

    private Vector3 _initialPosition = Vector3.zero;
    private Camera _camera = null;



    [SerializeField] private bool _disableCameraMovement = false;
    private void Start()
    {
        _initialPosition = transform.position;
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
        _camera.orthographicSize -= scroll;
        _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize, _scrollLimit.x, _scrollLimit.y);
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
}


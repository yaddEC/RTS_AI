using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniMapController : MonoBehaviour
{
    [SerializeField] bool _showCameraPosition = true;
    private static Material _indicatorMat;

    public float lineWidth;

    private Camera _minimapCam;
    private Camera _mainCamera;

    private Vector3 screenPosition1 = new Vector3(0f, 0f);
    private Vector3 screenPosition2 = new Vector3(Screen.width, Screen.height);

    private Ray _ray;
    private RaycastHit _hit;
    public Collider mapCollider;
    private void Start()
    {
        _mainCamera = Camera.main;

        if (_indicatorMat == null)
            _indicatorMat = new Material(Shader.Find("Sprites/Default"));
        _minimapCam = GetComponent<Camera>();
    }

    private (Vector3, Vector3) GetCameraWorldBounds()
    {
        Vector3 bottomLeftCorner = new Vector3(0f, 0f);
        Vector3 topRightCorner = new Vector3(1f, 1f);
        float dist = 1000f;

        _ray = _mainCamera.ViewportPointToRay(bottomLeftCorner);
        Vector3 bottomLeft = mapCollider.Raycast(_ray, out _hit, dist)
                ? _hit.point : Vector3.zero;

        _ray = _mainCamera.ViewportPointToRay(topRightCorner);
        Vector3 topRight = mapCollider.Raycast(_ray, out _hit, dist)
                ? _hit.point : Vector3.zero;

        return (bottomLeft, topRight);
    }

    public void OnPostRender()
    {
        if (!_showCameraPosition) return;
        (Vector3 minWorldPoint, Vector3 maxWorldPoint) = GetCameraWorldBounds();
        Vector3 minViewportPoint = _minimapCam.WorldToViewportPoint(minWorldPoint);
        Vector3 maxViewportPoint = _minimapCam.WorldToViewportPoint(maxWorldPoint);
        float minX = minViewportPoint.x;
        float minY = minViewportPoint.y;
        float maxX = maxViewportPoint.x;
        float maxY = maxViewportPoint.y;

        GL.PushMatrix();
        {
            _indicatorMat.SetPass(0);
            GL.LoadOrtho();

            GL.Begin(GL.QUADS);
            GL.Color(new Color(1f, 1f, 0.85f));
            {
                GL.Vertex(new Vector3(minX, minY + lineWidth, 0));
                GL.Vertex(new Vector3(minX, minY - lineWidth, 0));
                GL.Vertex(new Vector3(maxX, minY - lineWidth, 0));
                GL.Vertex(new Vector3(maxX, minY + lineWidth, 0));

                GL.Vertex(new Vector3(minX + lineWidth, minY, 0));
                GL.Vertex(new Vector3(minX - lineWidth, minY, 0));
                GL.Vertex(new Vector3(minX - lineWidth, maxY, 0));
                GL.Vertex(new Vector3(minX + lineWidth, maxY, 0));

                GL.Vertex(new Vector3(minX, maxY + lineWidth, 0));
                GL.Vertex(new Vector3(minX, maxY - lineWidth, 0));
                GL.Vertex(new Vector3(maxX, maxY - lineWidth, 0));
                GL.Vertex(new Vector3(maxX, maxY + lineWidth, 0));

                GL.Vertex(new Vector3(maxX + lineWidth, minY, 0));
                GL.Vertex(new Vector3(maxX - lineWidth, minY, 0));
                GL.Vertex(new Vector3(maxX - lineWidth, maxY, 0));
                GL.Vertex(new Vector3(maxX + lineWidth, maxY, 0));
            }
            GL.End();
        }
        GL.PopMatrix();
    }
}

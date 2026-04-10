
using UnityEngine;

public class DragLine : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    private Bird _bird;

    void Start()
    {
        // Get the LineRenderer component on the same GameObject
        _lineRenderer = GetComponent<LineRenderer>();
        if (_lineRenderer == null)
        {
            Debug.LogError("LineRenderer component not found on this GameObject.");
            enabled = false;
            return;
        }

        // Find the first Bird object in the scene
        _bird = FindFirstObjectByType<Bird>();

        Vector3 lineZeroPosition = new Vector3(
            _bird.transform.position.x,
            _bird.transform.position.y,
            -0.1f);

        if (_bird == null)
        {
            Debug.LogError("No Bird object found in the scene.");
            enabled = false;
            return;
        }

        // Ensure the line has at least 2 points
        _lineRenderer.positionCount = 2;

        // Set the first point to this object's position
        _lineRenderer.SetPosition(0, lineZeroPosition);
    }

    void Update()
    {
        if (_bird != null)
        {
            if (_bird.IsDragging)
            {
                _lineRenderer.enabled = true;
                _lineRenderer.SetPosition(1, _bird.transform.position);
            }
            else
            {
                _lineRenderer.enabled = false;
            }
        }
    }
}
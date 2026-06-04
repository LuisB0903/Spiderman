using UnityEngine;

public class RopeRenderer : MonoBehaviour
{
    public RopeController ropeController; // Referencia al RopeController
    public Transform handTransform;       // Transform de la mano del personaje
    private LineRenderer lineRenderer;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
            lineRenderer = gameObject.AddComponent<LineRenderer>();

        // Opcional: Configura el aspecto de la línea
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        lineRenderer.widthMultiplier = 0.05f;
    }

    void Update()
    {
        if (ropeController != null && ropeController.HasJoint())
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, handTransform.position);
            lineRenderer.SetPosition(1, ropeController.GetAnchorPoint());
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }
}

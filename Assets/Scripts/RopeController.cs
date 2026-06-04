using UnityEngine;

public class RopeController : MonoBehaviour
{
    public LayerMask grappleMask; // Capas válidas para enganchar la cuerda
    public float maxDistance = 10f; // Distancia máxima de la cuerda

    private DistanceJoint2D joint;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Al presionar el botón izquierdo del mouse
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 origin = rb.position;
            Vector2 direction = (mouseWorldPos - origin).normalized;

            RaycastHit2D hit = Physics2D.Raycast(origin, direction, maxDistance, grappleMask);

            if (hit.collider != null)
            {
                // Crear el joint si no existe
                if (joint == null)
                {
                    joint = gameObject.AddComponent<DistanceJoint2D>();
                    joint.autoConfigureConnectedAnchor = false;
                }
                joint.connectedAnchor = hit.point;
                joint.enableCollision = true;
                joint.distance = Vector2.Distance(origin, hit.point);
                joint.enabled = true;
            }
        }

        // Al soltar el botón izquierdo del mouse
        if (Input.GetMouseButtonUp(0))
        {
            if (joint != null)
            {
                Destroy(joint);
            }
        }

        // Recoger cuerda (acortar)
        if (joint != null && Input.GetKey(KeyCode.W))
        {
            joint.distance = Mathf.Max(1f, joint.distance - Time.deltaTime * 5f);
        }

        // Soltar cuerda (alargar)
        if (joint != null && Input.GetKey(KeyCode.S))
        {
            joint.distance = Mathf.Min(maxDistance, joint.distance + Time.deltaTime * 5f);
        }
    }
    public bool HasJoint()
    {
        return joint != null;
    }

    public Vector2 GetAnchorPoint()
    {
        return joint != null ? joint.connectedAnchor : (Vector2)transform.position;
    }

}

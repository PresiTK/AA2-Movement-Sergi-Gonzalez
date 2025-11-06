using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectPickup : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private float pickupRange = 2f;
    [SerializeField] private LayerMask pickupLayer;

    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private float speed = 10f;

    private Rigidbody object_moved;
    private float distance;

    void Update()
    {

        if (object_moved != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                distance -= scroll * 0.01f * speed; 
                if(distance < minDistance)
                {
                    distance = minDistance;
                }else if (distance> maxDistance)
                {
                    distance = maxDistance;
                }
            }

            if (Mouse.current.rightButton.isPressed)
            {
                Vector3 targetPosition = camera.transform.position + camera.transform.forward * distance;
                object_moved.MovePosition(targetPosition);
            }
            else
            {
                DropObject();
            }

            return;
        }

        if (Mouse.current.rightButton.isPressed)
        {
            PickupObject();
        }
    }

    private void PickupObject()
    {
        Ray ray = new Ray(camera.transform.position, camera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange, pickupLayer))
        {
            Rigidbody rb = hit.collider.attachedRigidbody;
            if (rb != null)
            {
                object_moved = rb;
                distance = hit.distance;
                object_moved.useGravity = false;
                object_moved.linearVelocity = Vector3.zero;
                object_moved.angularVelocity = Vector3.zero;
            }
        }
    }

    private void DropObject()
    {
        if (object_moved == null) return;

        object_moved.useGravity = true;
        object_moved = null;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class DragObject : MonoBehaviour
{
    public float dragDistance = 3f;
    public float dragSpeed = 10f;
    public float rotationSpeed = 100f;

    private Rigidbody grabbedRB;
    private bool isRotating = false;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, dragDistance))
            {
                if (hit.collider.TryGetComponent<Rigidbody>(out Rigidbody rb))
                {
                    grabbedRB = rb;
                    grabbedRB.useGravity = false;
                    grabbedRB.interpolation = RigidbodyInterpolation.None;
                }
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && grabbedRB != null)
        {
            grabbedRB.useGravity = true;
            grabbedRB.interpolation = RigidbodyInterpolation.Interpolate;
            grabbedRB = null;
        }

        if (grabbedRB != null)
        {
            if (Keyboard.current.rKey.isPressed)
            {
                isRotating = true;

                float mouseX = Mouse.current.delta.x.ReadValue();
                grabbedRB.transform.Rotate(Vector3.up, -mouseX * rotationSpeed * Time.deltaTime, Space.World);
            }
            else
            {
                isRotating = false;
            }

            Vector3 targetPos = transform.position + transform.forward * dragDistance;
            grabbedRB.MovePosition(Vector3.Lerp(grabbedRB.position, targetPos, Time.deltaTime * dragSpeed));
        }
    }

    public bool IsRotatingObject()
    {
        return grabbedRB != null && isRotating;
    }
}
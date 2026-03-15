using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;

    public float distance = 4f;
    public float mouseSensitivity = 300f;
    public float minPitch = -30f;
    public float maxPitch = 60f;

    public float collisionOffset = 0.3f;
    public LayerMask collisionMask;

    float yaw;
    float pitch;

    void Start()
    {
        if (!target)
            target = GameObject.FindWithTag("Player").transform;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (!target) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 pivot = target.position + Vector3.up * 1.7f;
        Vector3 desiredPosition = pivot - rotation * Vector3.forward * distance;

        RaycastHit hit;
        if (Physics.Linecast(pivot, desiredPosition, out hit, collisionMask))
        {
            desiredPosition = hit.point + hit.normal * collisionOffset;
        }

        transform.position = desiredPosition;
        transform.rotation = rotation;
    }
}
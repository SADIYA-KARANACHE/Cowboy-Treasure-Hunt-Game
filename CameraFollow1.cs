using UnityEngine;

public class CameraFollow1 : MonoBehaviour
{
    public Transform target;

    public float distance = 4f;
    public float height = 2f;
    public float mouseSensitivity = 200f;

    float yaw;

    void Start()
    {
        // start from current camera rotation
        yaw = transform.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // mouse movement
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

        Quaternion rotation = Quaternion.Euler(0, yaw, 0);

        // camera position behind player
        Vector3 offset = rotation * new Vector3(0, height, -distance);

        transform.position = target.position + offset;

        // camera looks at player
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
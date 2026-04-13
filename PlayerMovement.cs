using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 10f;
    public Transform cameraTransform;

    [Header("Human Walk Settings")]
    public float bobSpeed = 6f;
    public float bobAmount = 0.05f;
    public float swayAmount = 0.03f;

    private CharacterController controller;
    private float bobTimer = 0f;
    private Vector3 originalCenter;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalCenter = controller.center;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 inputDirection = new Vector3(h, 0, v).normalized;

        if (inputDirection.magnitude >= 0.1f)
        {
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;

            cameraForward.y = 0;
            cameraRight.y = 0;

            Vector3 moveDirection = cameraForward * v + cameraRight * h;

            controller.Move(moveDirection * speed * Time.deltaTime);

            // Smooth rotation (slightly less perfect)
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // 👉 Walking bob effect
            bobTimer += Time.deltaTime * bobSpeed;

            float bobOffsetY = Mathf.Sin(bobTimer) * bobAmount;
            float swayOffsetX = Mathf.Cos(bobTimer / 2) * swayAmount;

            controller.center = originalCenter + new Vector3(swayOffsetX, bobOffsetY, 0);
        }
        else
        {
            // Reset when idle
            bobTimer = 0f;
            controller.center = Vector3.Lerp(
                controller.center,
                originalCenter,
                Time.deltaTime * 5f
            );
        }
    }
}
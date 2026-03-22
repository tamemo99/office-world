using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleVRLocomotion : MonoBehaviour
{
    [Header("References")]
    public Transform head;   // CenterEyeAnchor or Main Camera inside OVRCameraRig

    [Header("Movement")]
    public float moveSpeed = 2.0f;
    public float gravity = -9.81f;

    [Header("Desktop Look")]
    public float mouseSensitivity = 2f;
    public bool lockCursor = true;

    private CharacterController controller;
    private float verticalVelocity;
    private float yaw;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (head == null)
        {
            Camera cam = Camera.main;
            if (cam != null) head = cam.transform;
        }

        yaw = transform.eulerAngles.y;

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        if (head == null) return;

        UpdateCharacterControllerToHead();
        HandleRotation();
        HandleMovement();
    }

    void UpdateCharacterControllerToHead()
    {
        // Keep capsule centered under the user's head
        Vector3 headLocalPos = transform.InverseTransformPoint(head.position);

        controller.height = Mathf.Clamp(headLocalPos.y, 1.0f, 2.0f);

        Vector3 center = controller.center;
        center.x = headLocalPos.x;
        center.z = headLocalPos.z;
        center.y = controller.height / 2f;
        controller.center = center;
    }

    void HandleRotation()
    {
        // Desktop mouse turning
        float mouseX = Input.GetAxis("Mouse X");
        yaw += mouseX * mouseSensitivity;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    void HandleMovement()
    {
        // Keyboard input
        float inputX = Input.GetAxis("Horizontal"); // A/D
        float inputY = Input.GetAxis("Vertical");   // W/S

        // Quest controller thumbstick input
        Vector2 stick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);

        // Use whichever input is larger
        Vector2 moveInput = new Vector2(inputX, inputY);
        if (stick.sqrMagnitude > moveInput.sqrMagnitude)
            moveInput = stick;

        // Move relative to where the headset is looking, but only on the horizontal plane
        Vector3 forward = head.forward;
        Vector3 right = head.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = forward * moveInput.y + right * moveInput.x;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * moveSpeed * Time.deltaTime);
    }
}
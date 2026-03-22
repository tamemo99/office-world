using UnityEngine;

public class DesktopRigMover : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float lookSpeed = 2f;

    float yaw;
    float pitch;
    Transform centerEye;

    void Start()
    {
        centerEye = Camera.main.transform;
        yaw = transform.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.W)) v += 1f;
        if (Input.GetKey(KeyCode.S)) v -= 1f;
        if (Input.GetKey(KeyCode.D)) h += 1f;
        if (Input.GetKey(KeyCode.A)) h -= 1f;

        Vector3 forward = centerEye.forward;
        Vector3 right = centerEye.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        transform.position += (forward * v + right * h) * moveSpeed * Time.deltaTime;

        yaw += Input.GetAxisRaw("Mouse X") * lookSpeed;
        pitch -= Input.GetAxisRaw("Mouse Y") * lookSpeed;
        pitch = Mathf.Clamp(pitch, -80f, 80f);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        centerEye.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
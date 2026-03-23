using UnityEngine;
using UnityEngine.UI;

public class NotebookVRModeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NotebookUIController uiController;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Player Movement To Disable")]
    [SerializeField] private MonoBehaviour[] movementScriptsToDisable;

    [Header("VR Input")]
    [SerializeField] private OVRInput.Button closeButton = OVRInput.Button.Four;
    [SerializeField] private OVRInput.Axis2D scrollStick = OVRInput.Axis2D.PrimaryThumbstick;

    [Header("Scroll Settings")]
    [SerializeField] private float scrollSpeed = 1.5f;
    [SerializeField] private float deadzone = 0.2f;

    private void Update()
    {
        if (uiController == null)
            return;

        bool notebookOpen = uiController.IsOpen();

        SetMovementEnabled(!notebookOpen);

        if (!notebookOpen)
            return;

        HandleVRScroll();
        HandleVRClose();
    }

    private void HandleVRScroll()
    {
        if (scrollRect == null)
            return;

        Vector2 stickInput = OVRInput.Get(scrollStick);

        if (Mathf.Abs(stickInput.y) < deadzone)
            return;

        float current = scrollRect.verticalNormalizedPosition;
        float next = current + stickInput.y * scrollSpeed * Time.deltaTime;
        scrollRect.verticalNormalizedPosition = Mathf.Clamp01(next);
    }

    private void HandleVRClose()
    {
        if (OVRInput.GetDown(closeButton))
        {
            uiController.CloseNotebook();
        }
    }

    private void SetMovementEnabled(bool enabledState)
    {
        if (movementScriptsToDisable == null)
            return;

        for (int i = 0; i < movementScriptsToDisable.Length; i++)
        {
            if (movementScriptsToDisable[i] != null)
            {
                movementScriptsToDisable[i].enabled = enabledState;
            }
        }
    }
}
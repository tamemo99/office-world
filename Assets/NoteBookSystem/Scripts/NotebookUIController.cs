using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NotebookUIController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Transform xrCamera;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Panel Positioning")]
    [SerializeField] private float distanceFromCamera = 0.8f;
    [SerializeField] private float verticalOffset = 0.2f;
    [SerializeField] private float minimumWorldY = 1.0f;

    private bool isOpen;

    private void Start()
    {
        CloseNotebook();
    }

    public void OpenNotebook(NotebookData data)
    {
        if (data == null)
        {
            Debug.LogWarning("NotebookUIController: NotebookData is missing.");
            return;
        }

        if (panelRoot == null || titleText == null || bodyText == null || xrCamera == null)
        {
            Debug.LogWarning("NotebookUIController: One or more references are missing.");
            return;
        }

        titleText.text = data.NotebookTitle;
        bodyText.text = data.NotebookText;

        PositionCanvasInFrontOfPlayer();

        panelRoot.SetActive(true);
        isOpen = true;

        Canvas.ForceUpdateCanvases();

        if (scrollRect != null)
        {
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    public void CloseNotebook()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }

        if (scrollRect != null)
        {
            scrollRect.StopMovement();
        }

        isOpen = false;
    }

    public bool IsOpen()
    {
        return isOpen;
    }

    private void PositionCanvasInFrontOfPlayer()
    {
        Vector3 forward = xrCamera.forward;
        forward.y = 0f;
        forward.Normalize();

        if (forward.sqrMagnitude < 0.001f)
        {
            forward = xrCamera.parent != null ? xrCamera.parent.forward : Vector3.forward;
            forward.y = 0f;
            forward.Normalize();
        }

        Vector3 targetPosition = xrCamera.position + forward * distanceFromCamera + Vector3.up * verticalOffset;

        if (targetPosition.y < minimumWorldY)
        {
            targetPosition.y = minimumWorldY;
        }

        transform.position = targetPosition;

        Vector3 lookDirection = transform.position - xrCamera.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }
}
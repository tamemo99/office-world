using UnityEngine;
using TMPro;

public class NotebookUIController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panelRoot;
    public TMP_Text titleText;
    public TMP_Text bodyText;
    public Transform xrCamera;

    private bool isOpen;

    private void Start()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void OpenNotebook(NotebookData data)
    {
        if (data == null || panelRoot == null) return;

        titleText.text = data.notebookTitle;
        bodyText.text = data.notebookText;

        PositionPanelInFrontOfPlayer();
        panelRoot.SetActive(true);
        isOpen = true;
    }

    public void CloseNotebook()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        isOpen = false;
    }

    public bool IsOpen()
    {
        return isOpen;
    }

    private void PositionPanelInFrontOfPlayer()
    {
        if (xrCamera == null || panelRoot == null) return;

        Vector3 forward = xrCamera.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 targetPosition = xrCamera.position + forward * 0.8f + Vector3.down * 0.1f;
        panelRoot.transform.position = targetPosition;

        Vector3 lookDirection = panelRoot.transform.position - xrCamera.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            panelRoot.transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }
}
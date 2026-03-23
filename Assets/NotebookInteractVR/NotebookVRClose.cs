using UnityEngine;

public class NotebookVRCloseInput : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NotebookUIController uiController;

    [Header("VR Input")]
    [SerializeField] private OVRInput.Button closeButton = OVRInput.Button.Two;

    private void Update()
    {
        if (uiController == null)
            return;

        if (!uiController.IsOpen())
            return;

        if (OVRInput.GetDown(closeButton))
        {
            uiController.CloseNotebook();
        }
    }
}
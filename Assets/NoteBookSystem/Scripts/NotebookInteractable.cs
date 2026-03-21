using UnityEngine;

public class NotebookInteractable : MonoBehaviour
{
    public NotebookData notebookData;
    public NotebookUIController uiController;

    private bool isOpen;

    public void ToggleNotebook()
    {
        if (uiController == null || notebookData == null) return;

        if (isOpen)
        {
            uiController.CloseNotebook();
            isOpen = false;
        }
        else
        {
            uiController.OpenNotebook(notebookData);
            isOpen = true;
        }
    }

    public void ForceClose()
    {
        if (uiController != null)
            uiController.CloseNotebook();

        isOpen = false;
    }
}
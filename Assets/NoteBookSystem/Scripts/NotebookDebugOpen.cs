using UnityEngine;

public class NotebookDebugOpen : MonoBehaviour
{
    public NotebookInteractable notebookInteractable;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            notebookInteractable.ToggleNotebook();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            notebookInteractable.ForceClose();
        }
    }
}
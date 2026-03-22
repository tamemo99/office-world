using UnityEngine;

public class NotebookDebugOpen : MonoBehaviour
{
    [SerializeField] private NotebookInteractable notebookInteractable;
    [SerializeField] private KeyCode debugToggleKey = KeyCode.N;
    [SerializeField] private KeyCode debugCloseKey = KeyCode.Escape;

    private void Update()
    {
        if (notebookInteractable == null)
            return;

        if (Input.GetKeyDown(debugToggleKey))
        {
            notebookInteractable.ToggleNotebook();
        }

        if (Input.GetKeyDown(debugCloseKey))
        {
            notebookInteractable.ForceClose();
        }
    }
}
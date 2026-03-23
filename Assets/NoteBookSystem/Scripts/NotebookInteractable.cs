using UnityEngine;

public class NotebookInteractable : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NotebookData notebookData;
    [SerializeField] private NotebookUIController uiController;

    [Header("Keyboard Input")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private bool playerInRange;

    private void Update()
    {
        if (!playerInRange)
            return;

        if (Input.GetKeyDown(interactKey))
        {
            ToggleNotebook();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    public bool IsPlayerInRange()
    {
        return playerInRange;
    }

    public void TryOpenNotebook()
    {
        if (uiController == null || notebookData == null)
        {
            Debug.LogWarning("NotebookInteractable: Missing UI controller or notebook data.");
            return;
        }

        uiController.OpenNotebook(notebookData);
    }

    public void ToggleNotebook()
    {
        if (uiController == null || notebookData == null)
        {
            Debug.LogWarning("NotebookInteractable: Missing UI controller or notebook data.");
            return;
        }

        if (uiController.IsOpen())
        {
            uiController.CloseNotebook();
            return;
        }

        uiController.OpenNotebook(notebookData);
    }

    public void OpenNotebook()
    {
        if (uiController == null || notebookData == null)
        {
            Debug.LogWarning("NotebookInteractable: Missing UI controller or notebook data.");
            return;
        }

        if (uiController.IsOpen())
            return;

        uiController.OpenNotebook(notebookData);
    }

    public void ForceClose()
    {
        if (uiController != null)
        {
            uiController.CloseNotebook();
        }
    }
}
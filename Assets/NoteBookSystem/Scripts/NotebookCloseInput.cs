using UnityEngine;

public class NotebookCloseInput : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NotebookUIController uiController;

    [Header("Keyboard Input")]
    [SerializeField] private KeyCode closeKey = KeyCode.Escape;

    private void Update()
    {
        if (uiController == null)
            return;

        if (!uiController.IsOpen())
            return;

        if (Input.GetKeyDown(closeKey))
        {
            uiController.CloseNotebook();
        }
    }
}
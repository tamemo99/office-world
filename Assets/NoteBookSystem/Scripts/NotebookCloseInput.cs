using UnityEngine;
using UnityEngine.InputSystem;

public class NotebookCloseInput : MonoBehaviour
{
    public NotebookUIController uiController;
    public InputActionReference closeAction;

    private void OnEnable()
    {
        if (closeAction != null)
            closeAction.action.Enable();
    }

    private void OnDisable()
    {
        if (closeAction != null)
            closeAction.action.Disable();
    }

    private void Update()
    {
        if (uiController == null || closeAction == null) return;

        if (uiController.IsOpen() && closeAction.action.WasPressedThisFrame())
        {
            uiController.CloseNotebook();
        }
    }
}
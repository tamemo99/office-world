using UnityEngine;

public class NotebookVROpenInput : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NotebookInteractable notebookInteractable;

    [Header("VR Input")]
    [SerializeField] private OVRInput.Button openButton = OVRInput.Button.One;

    private void Reset()
    {
        notebookInteractable = GetComponent<NotebookInteractable>();
    }

    private void Update()
    {
        if (notebookInteractable == null)
            return;

        if (!notebookInteractable.IsPlayerInRange())
            return;

        if (OVRInput.GetDown(openButton))
        {
            notebookInteractable.TryOpenNotebook();
        }
    }
}
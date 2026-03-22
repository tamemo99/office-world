using UnityEngine;

public class NotebookData : MonoBehaviour
{
    [Header("Notebook Content")]
    [SerializeField] private string notebookTitle = "Untitled Notebook";

    [TextArea(10, 40)]
    [SerializeField] private string notebookText = "Write your notebook text here.";

    public string NotebookTitle => notebookTitle;
    public string NotebookText => notebookText;
}
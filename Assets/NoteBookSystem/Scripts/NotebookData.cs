using UnityEngine;

public class NotebookData : MonoBehaviour
{
    [Header("Notebook Content")]
    public string notebookTitle = "Untitled Notebook";

    [TextArea(10, 40)]
    public string notebookText = "Write your notebook text here.";
}
using UnityEngine;
using UnityEngine.UI;

public class NotebookScrollDebugInput : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NotebookUIController uiController;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Scroll Settings")]
    [SerializeField] private float stepAmount = 0.08f;

    private void Update()
    {
        if (uiController == null || scrollRect == null)
            return;

        if (!uiController.IsOpen())
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition + stepAmount
            );
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition - stepAmount
            );
        }

        if (Input.GetKeyDown(KeyCode.PageUp))
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition + 0.2f
            );
        }

        if (Input.GetKeyDown(KeyCode.PageDown))
        {
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(
                scrollRect.verticalNormalizedPosition - 0.2f
            );
        }
    }
}
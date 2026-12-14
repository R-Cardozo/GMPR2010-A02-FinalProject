using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RuntimeLogUI : MonoBehaviour
{
    #region Inspector Variables
    
    [Header("UI Log")]
    [SerializeField] private TMP_Text logText;
    [SerializeField] private ScrollRect scrollRect;

    #endregion
    
    #region Unity Methods

    private void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    private void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    #endregion
    
    #region Private Methods

    private void HandleLog(string message, string stackTrace, LogType type)
    {
        logText.text += message + "\n";
        StartCoroutine(ScrollToBottom());
    }

    private IEnumerator ScrollToBottom()
    {
        yield return new WaitForEndOfFrame();

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    #endregion
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;

public class RuntimeLogUI : MonoBehaviour
{
    #region Inspector Variables
    
    [Header("UI Log")]
    [SerializeField] private TMP_Text logText;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Log Settings")]
    [SerializeField] private int maxLogLines = 100;

    #endregion

    #region Private Variables

    private List<String> logMessages = new List<string>();
    private bool isScrolling;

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

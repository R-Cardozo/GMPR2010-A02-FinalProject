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
}

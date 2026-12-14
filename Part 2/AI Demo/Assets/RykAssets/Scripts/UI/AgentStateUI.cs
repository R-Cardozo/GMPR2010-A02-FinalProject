using TMPro;
using UnityEngine;

public class AgentStateUI : MonoBehaviour
{
    #region Inspector Variables

    [Header("Agent Settings")]
    [SerializeField] private AgentController controller;

    [Header("UI Settings")]
    [SerializeField] private TMP_Text agentNameText;
    [SerializeField] private TMP_Text currentStateText;

    #endregion
}

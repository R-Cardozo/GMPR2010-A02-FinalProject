using TMPro;
using UnityEngine;

public class SaboteurStateUI : MonoBehaviour
{
    #region Inspector Variables

    [Header("Agent Settings")]
    [SerializeField] private SaboteurController controller;

    [Header("UI Settings")]
    [SerializeField] private TMP_Text agentNameText;
    [SerializeField] private TMP_Text currentStateText;

    #endregion
    
    #region Unity Methods

    private void Update()
    {
        if(controller == null)
            return;
        
        if(agentNameText != null)
            agentNameText.text = controller.AgentName;
        
        if(currentStateText != null)
            currentStateText.text = controller.CurrentState.ToString();
    }

    #endregion
}

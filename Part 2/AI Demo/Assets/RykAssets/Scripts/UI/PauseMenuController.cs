using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Adjusted PauseMenuController to automatically determine previous states to prevent
// unwanted behaviour when pausing/resuming in various panels
public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private UIInputReader inputReader;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private List<GameObject> hideWhilePaused; // Hide game objects while in pause menu
    [SerializeField] private List<MonoBehaviour> disableWhilePaused; // Disable game behaviour while in pause menu
    
    private GameObject previousSelected;
    private bool isPaused;

    // Check previous cursor visibility and lock mode
    private bool previousCursorVisibility;
    private CursorLockMode previousCursorLockState;

    // Track the states of objects/components
    private bool[] previousObjectStates;
    private bool[] previousComponentStates;

    private void OnEnable () => inputReader.PauseEvent += TogglePause;
    private void OnDisable () => inputReader.PauseEvent -= TogglePause;

    private void Start()
    {
        // Keep cursor visible during gameplay
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void OnDestroy()
    {
        // Game time restored when exiting game to main menu
        Time.timeScale = 1f;
    }

    private void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            // Save currently selected UI object
            previousSelected = EventSystem.current.currentSelectedGameObject;

            pausePanel.SetActive(true);

            // Set previous cursor states
            previousCursorVisibility = Cursor.visible;
            previousCursorLockState = Cursor.lockState;

            // Store previous states
            previousObjectStates = new bool[hideWhilePaused.Count];
            previousComponentStates = new bool[disableWhilePaused.Count];

            // Set states of objects
            for(int i = 0; i < hideWhilePaused.Count; i++)
                previousObjectStates[i] = hideWhilePaused[i].activeSelf;
            
            // Set states of components
            for(int i = 0; i < disableWhilePaused.Count; i++)
                previousComponentStates[i] = disableWhilePaused[i].enabled;
        }
        else
        {
            pausePanel.SetActive(false);
        }

        if (isPaused)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = previousCursorVisibility;
            Cursor.lockState = previousCursorLockState;   
        }

        if (isPaused)
        {
            foreach(GameObject obj in hideWhilePaused)
                obj.SetActive(false);

            foreach(MonoBehaviour component in disableWhilePaused)
                component.enabled = false;
        }
        else
        {
            RestoreComponents();
            RestoreSelection();
        }

        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void Resume() // Add public Resume() method for resume button
    {
        // Restore cursor state
        Cursor.visible = previousCursorVisibility;
        Cursor.lockState = previousCursorLockState;

        isPaused = false;
        pausePanel.SetActive(false);
        
        // Restore components and keyboard/gamepad selection
        RestoreComponents();
        RestoreSelection();

        Time.timeScale = 1f;
    }

    private void RestoreComponents()
    {
        // Restore previous states
        
        // GameObject states
        for(int i = 0; i < hideWhilePaused.Count; i++)
            hideWhilePaused[i].SetActive(previousObjectStates[i]);

        // Component states
        for(int i = 0; i < disableWhilePaused.Count; i++)
            disableWhilePaused[i].enabled = previousComponentStates[i];
    }

    // Restore previous selection for keyboard & gamepad navigation
    private void RestoreSelection()
    {
        if(previousSelected != null && previousSelected.activeInHierarchy)
            EventSystem.current.SetSelectedGameObject(previousSelected);
    }
}
using UnityEngine;
using UnityEngine.UI;

public class TerrainAccessibilityToggle : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private TerrainAccessibilitySetting setting;
    [SerializeField] private Toggle accessibilityToggle;

    private void OnEnable()
    {
        accessibilityToggle.onValueChanged.AddListener(HandleToggleChanged);
    }

    private void OnDisable()
    {
        accessibilityToggle.onValueChanged.RemoveListener(HandleToggleChanged);
    }

    private void HandleToggleChanged(bool accessible)
    {
        gridGenerator.SetTerrainAccessibility(setting);
    }
}

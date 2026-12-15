using UnityEngine;
using UnityEngine.UI;

public class TerrainAccessibilityToggle : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private Toggle accessibilityToggle;

    [Header("Terrain")]
    [SerializeField] private TerrainType terrainType;

    private void OnEnable()
    {
        accessibilityToggle.onValueChanged.AddListener(HandleToggleChanged);
    }

    private void OnDisable()
    {
        accessibilityToggle.onValueChanged.RemoveListener(HandleToggleChanged);
    }

    private void Start()
    {
        // Set initial toggle without triggering event
        accessibilityToggle.SetIsOnWithoutNotify(gridGenerator.GetTerrainAccessibility(terrainType));
    }

    private void HandleToggleChanged(bool accessible)
    {
        // Revert toggle if accessibility change is rejected
        bool accepted = gridGenerator.SetTerrainAccessibility(terrainType, accessible);

        if(!accepted)
            accessibilityToggle.SetIsOnWithoutNotify(gridGenerator.GetTerrainAccessibility(terrainType));
    }
}

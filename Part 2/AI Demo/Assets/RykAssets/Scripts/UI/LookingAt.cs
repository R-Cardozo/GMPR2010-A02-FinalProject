using UnityEngine;
using TMPro;

public class LookingAt : MonoBehaviour
{
    [SerializeField] private StringVariable _lookingAt;
    [SerializeField] private TMP_Text _lookingAtText;
    [SerializeField] private GameObject _lookingAtPrompt;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        bool hasTarget = !string.IsNullOrEmpty(_lookingAt.Value);
        
        _lookingAtPrompt.SetActive(hasTarget);

        if(hasTarget)
            _lookingAtText.text = _lookingAt.Value;
    }
}
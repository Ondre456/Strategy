using TMPro;
using UnityEngine;

public class BaseStorageView : MonoBehaviour
{
    [SerializeField] private BaseStorage _storage;
    [SerializeField] private TMP_Text _resourcesText;
    [SerializeField] private string _prefix = "Ресурсы: ";

    private void OnEnable()
    {
        if (_storage != null)
        {
            _storage.ResourcesChanged += UpdateText;
            UpdateText(_storage.TotalResources);
        }
    }

    private void OnDisable()
    {
        if (_storage != null)
        {
            _storage.ResourcesChanged -= UpdateText;
        }
    }

    private void UpdateText(int totalResources)
    {
        if (_resourcesText != null)
        {
            _resourcesText.text = $"{_prefix}{totalResources}";
        }
    }
}

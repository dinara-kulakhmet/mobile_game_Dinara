using TMPro;
using UnityEngine;
using UnityEngine.Localization;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedNumberText : MonoBehaviour
{
    [SerializeField] LocalizedString localizedString;
    [SerializeField] int value;

    TMP_Text label;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        localizedString.Arguments = new object[] { value };
        localizedString.StringChanged += OnStringChanged; 
        localizedString.RefreshString();
    }

    void OnDisable()
    {
        localizedString.StringChanged -= OnStringChanged;
    }

    void OnStringChanged(string text)
    {
        label.text = text;
    }

    public void SetValue(int newValue)
    {
        value = newValue;
        if (!isActiveAndEnabled) return; 
        localizedString.Arguments = new object[] { value };
        localizedString.RefreshString();
    }
}

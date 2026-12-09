using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageSwitcher : MonoBehaviour
{
    const string PrefKey = "language";

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        string code = PlayerPrefs.GetString(PrefKey, "en");
        Apply(code);
    }

    public void SetKazakh()  => SetLanguage("kk");
    public void SetRussian() => SetLanguage("ru");
    public void SetEnglish() => SetLanguage("en");

    void SetLanguage(string code)
    {
        PlayerPrefs.SetString(PrefKey, code);
        PlayerPrefs.Save();
        Apply(code);
    }

    static void Apply(string code)
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
        if (locale != null) LocalizationSettings.SelectedLocale = locale;
    }
}

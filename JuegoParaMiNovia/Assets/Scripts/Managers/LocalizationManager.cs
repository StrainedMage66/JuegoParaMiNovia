using System;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance { get; private set; }

    [SerializeField] private LocalizationTable localizationTable;

    public bool IsEnglish { get; private set; }
    public event Action OnLanguageChanged;

    private const string LANG_PREF_KEY = "GameLanguageEN";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        IsEnglish = PlayerPrefs.GetInt(LANG_PREF_KEY, 0) == 1;
    }

    public void SetLanguage(bool english)
    {
        if (IsEnglish == english) return;
        IsEnglish = english;
        PlayerPrefs.SetInt(LANG_PREF_KEY, IsEnglish ? 1 : 0);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }

    public void ToggleLanguage()
    {
        SetLanguage(!IsEnglish);
    }

    public string Get(string key)
    {
        if (localizationTable == null) return key;
        return localizationTable.GetText(key, IsEnglish);
    }
}
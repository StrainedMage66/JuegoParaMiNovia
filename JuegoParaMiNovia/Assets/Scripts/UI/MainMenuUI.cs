using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Paneles y Botones Iniciales")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject firstMainButton;
    [SerializeField] private GameObject firstSettingsButton;
    [SerializeField] private GameObject firstCreditsButton;

    [Header("Controles de Ajustes")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TextMeshProUGUI languageValueText;

    private InputAction _backAction;

    private void Awake()
    {
        _backAction = new InputAction(binding: "<Gamepad>/buttonEast");
        _backAction.performed += _ => BackToMain();
    }

    private void OnEnable() => _backAction.Enable();
    private void OnDisable() => _backAction.Disable();

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
            sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
        }
        UpdateLanguageLabel();
        ShowPanel(mainPanel, firstMainButton);
    }

    public void OnPlayPressed() => SceneLoaderManager.Instance.LoadSceneViaLoadingScreen("2_PicnicGarden");
    public void OnSettingsPressed() => ShowPanel(settingsPanel, firstSettingsButton);
    public void OnCreditsPressed() => ShowPanel(creditsPanel, firstCreditsButton);
    public void OnExitPressed() => Application.Quit();

    public void OnMusicChanged(float val) => AudioManager.Instance?.SetMusicVolume(val);
    public void OnSfxChanged(float val) => AudioManager.Instance?.SetSfxVolume(val);

    public void OnToggleLanguagePressed()
    {
        LocalizationManager.Instance?.ToggleLanguage();
        UpdateLanguageLabel();
    }

    public void BackToMain()
    {
        if (!mainPanel.activeSelf) ShowPanel(mainPanel, firstMainButton);
    }

    private void ShowPanel(GameObject target, GameObject focusObj)
    {
        mainPanel.SetActive(target == mainPanel);
        settingsPanel.SetActive(target == settingsPanel);
        creditsPanel.SetActive(target == creditsPanel);
        if (UnityEngine.EventSystems.EventSystem.current != null && focusObj != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(focusObj);
    }

    private void UpdateLanguageLabel()
    {
        if (languageValueText != null && LocalizationManager.Instance != null)
            languageValueText.text = LocalizationManager.Instance.IsEnglish ? "English" : "Español";
    }
}
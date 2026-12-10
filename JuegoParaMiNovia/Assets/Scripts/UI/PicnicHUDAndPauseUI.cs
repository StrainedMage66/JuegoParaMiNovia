using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class PicnicHUDAndPauseUI : MonoBehaviour
{
    [Header("Referencias Gameplay")]
    [SerializeField] private PicnicMatchManager matchManager;
    [SerializeField] private PicnicDiceDirector diceDirector;
    
    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI clockText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Slider qualitySlider;
    [SerializeField] private Image diceIconImage;
    [SerializeField] private TextMeshProUGUI diceTitleText;
    [SerializeField] private TextMeshProUGUI diceHintText;
    [SerializeField] private TextMeshProUGUI turnTimerText;
    [SerializeField] private GameObject voucherBanner;
    [SerializeField] private TextMeshProUGUI voucherBannerText;
    
    [Header("Pausa y Ajustes")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject firstPauseButton;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TextMeshProUGUI languageText;
    
    [Header("Pantalla Final / Game Over")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private GameObject firstEndButton;
    [SerializeField] private TextMeshProUGUI endTitleText;
    [SerializeField] private TextMeshProUGUI endSummaryText;
    private DiceFaceData _activeFace;

    private void OnEnable() {
        matchManager.OnClockChanged += UpdateClock;
        matchManager.OnStatsChanged += UpdateStats;
        matchManager.OnVoucherUnlocked += ShowVoucherPopup;
        matchManager.OnMatchFinished += ShowEndScreen;
        diceDirector.OnDiceTurnStarted += UpdateDiceCard;
        diceDirector.OnTurnTimerTick += t => turnTimerText.text = $"{Mathf.CeilToInt(t)}s";
    }
    private void OnDisable() {
        matchManager.OnClockChanged -= UpdateClock;
        matchManager.OnStatsChanged -= UpdateStats;
        matchManager.OnVoucherUnlocked -= ShowVoucherPopup;
        matchManager.OnMatchFinished -= ShowEndScreen;
        if (GameStateManager.Instance != null) GameStateManager.Instance.OnPauseChanged -= TogglePausePanel;
        if (LocalizationManager.Instance != null) LocalizationManager.Instance.OnLanguageChanged -= RefreshLocalizedFields;
    }
    private void Start() {
        if (GameStateManager.Instance != null) GameStateManager.Instance.OnPauseChanged += TogglePausePanel;//
        if (LocalizationManager.Instance != null) LocalizationManager.Instance.OnLanguageChanged += RefreshLocalizedFields; //
        pausePanel.SetActive(false);
        endPanel.SetActive(false);
        voucherBanner.SetActive(false);
        if (AudioManager.Instance != null) {
            musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
            sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
        }
        RefreshLocalizedFields();
    }
    private void UpdateClock(float time) {
        int total = Mathf.CeilToInt(time);
        clockText.text = $"{total / 60:00}:{total % 60:00}";
    }
    private void UpdateStats(float qualityNorm, int score) {
        qualitySlider.value = qualityNorm;
        scoreText.text = score.ToString("N0");
    }
    private void UpdateDiceCard(DiceFaceData face, float duration) {
        _activeFace = face;
        if (diceIconImage != null && face.faceIcon != null) diceIconImage.sprite = face.faceIcon;
        RefreshLocalizedFields();
    }
    private void ShowVoucherPopup(int index) {
        StopAllCoroutines();
        StartCoroutine(VoucherRoutine(index));
    }
    private IEnumerator VoucherRoutine(int index) {
        voucherBanner.SetActive(true);
        voucherBannerText.text = LocalizationManager.Instance.Get($"VOUCHER_{index}");
        yield return new WaitForSeconds(4f);
        voucherBanner.SetActive(false);
    }
    private void TogglePausePanel(bool paused) {
        pausePanel.SetActive(paused);
        if (paused) GameStateManager.Instance.FocusUIElement(firstPauseButton);
    }
    private void ShowEndScreen(bool victory, int finalScore, int vouchersCount, float quality) {
        endPanel.SetActive(true);
        bool en = LocalizationManager.Instance != null && LocalizationManager.Instance.IsEnglish;
        endTitleText.text = victory ? (en ? "Perfect Picnic!" : "¡Picnic Listo!") : "Game Over";
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(en ? $"Final Score: {finalScore:N0}" : $"Puntaje Final: {finalScore:N0}");
        for (int i = 1; i <= vouchersCount; i++)
            sb.AppendLine($"• {LocalizationManager.Instance.Get($"VOUCHER_{i}")}");
        endSummaryText.text = sb.ToString();
        GameStateManager.Instance.FocusUIElement(firstEndButton);
    }
    private void RefreshLocalizedFields() {
        if (LocalizationManager.Instance == null) return;
        if (languageText != null) languageText.text = LocalizationManager.Instance.IsEnglish ? "English" : "Español";
        if (_activeFace != null) {
            diceTitleText.text = LocalizationManager.Instance.Get(_activeFace.eventTitleKey);
            diceHintText.text = LocalizationManager.Instance.Get(_activeFace.eventHintKey);
        }
    }
    public void OnResumeButton() => GameStateManager.Instance?.SetPaused(false);
    public void OnRetryButton() => SceneLoaderManager.Instance?.LoadSceneViaLoadingScreen("2_PicnicGarden");
    public void OnMainMenuButton() => SceneLoaderManager.Instance?.LoadSceneViaLoadingScreen("0_MainMenu");
    public void OnMusicChanged(float val) => AudioManager.Instance?.SetMusicVolume(val);
    public void OnSfxChanged(float val) => AudioManager.Instance?.SetSfxVolume(val);
    public void OnLanguageToggle() => LocalizationManager.Instance?.ToggleLanguage();
}
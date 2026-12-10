using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer y Canales")]
    [SerializeField] private AudioMixer mainMixer;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips Base")]
    [SerializeField] private AudioClip backgroundMusic;

    private const string MUSIC_PARAM = "MusicVol";
    private const string SFX_PARAM = "SFXVol";

    public float MusicVolume { get; private set; } = 0.8f;
    public float SfxVolume { get; private set; } = 0.8f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = PlayerPrefs.GetFloat(MUSIC_PARAM, 0.8f);
        SfxVolume = PlayerPrefs.GetFloat(SFX_PARAM, 0.8f);
    }

    private void Start()
    {
        SetMusicVolume(MusicVolume);
        SetSfxVolume(SfxVolume);

        if (backgroundMusic != null && musicSource != null && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void SetMusicVolume(float normalizedValue)
    {
        MusicVolume = Mathf.Clamp(normalizedValue, 0.0001f, 1f);
        if (mainMixer != null)
            mainMixer.SetFloat(MUSIC_PARAM, Mathf.Log10(MusicVolume) * 20f);
        PlayerPrefs.SetFloat(MUSIC_PARAM, MusicVolume);
    }

    public void SetSfxVolume(float normalizedValue)
    {
        SfxVolume = Mathf.Clamp(normalizedValue, 0.0001f, 1f);
        if (mainMixer != null)
            mainMixer.SetFloat(SFX_PARAM, Mathf.Log10(SfxVolume) * 20f);
        PlayerPrefs.SetFloat(SFX_PARAM, SfxVolume);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }
}
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Müzik")]
    public AudioClip bgmClip;
    [Range(0f, 1f)] public float musicVolume = 0.5f;

    [Header("Ses Efektleri")]
    public AudioClip jumpSound;
    public AudioClip springSound;
    public AudioClip collectHealthSound;
    public AudioClip gameOverSound;
    public AudioClip buttonClickSound;
    public AudioClip brokenPlatformJumpSound;
    public AudioClip enemyDeathSound;
    public AudioClip shieldEquipSound;
    public AudioClip shieldHitSound;
    public AudioClip shieldBreakSound;
    public AudioClip enemySwordSwingSound;
    public AudioClip useFuelSound;
    public AudioClip highScoreSound;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private bool isMutedBGM;
    private bool isMutedSFX;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        sfxSource.playOnAwake = false;

        isMutedBGM = PlayerPrefs.GetInt("MutedBGM", 0) == 1;
        isMutedSFX = PlayerPrefs.GetInt("MutedSFX", 0) == 1;
    }

    void Start()
    {
        musicSource.clip = bgmClip;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.mute = isMutedBGM;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && !isMutedSFX) sfxSource.PlayOneShot(clip);
    }

    public void StopAllSFX()
    {
        sfxSource.Stop();
    }

    public bool ToggleBGM()
    {
        isMutedBGM = !isMutedBGM;
        musicSource.mute = isMutedBGM;
        PlayerPrefs.SetInt("MutedBGM", isMutedBGM ? 1 : 0);
        PlayerPrefs.Save();
        PlaySFX(buttonClickSound);
        return isMutedBGM;
    }

    public bool ToggleSFX()
    {
        isMutedSFX = !isMutedSFX;
        if (isMutedSFX) StopAllSFX();
        PlayerPrefs.SetInt("MutedSFX", isMutedSFX ? 1 : 0);
        PlayerPrefs.Save();
        PlaySFX(buttonClickSound);
        return isMutedSFX;
    }

    public bool IsBGMMuted() { return isMutedBGM; }
    public bool IsSFXMuted() { return isMutedSFX; }
}
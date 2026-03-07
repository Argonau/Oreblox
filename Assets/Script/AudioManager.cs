using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;
    public AudioSource uiSource;
    public AudioSource ambientSource; // [ใหม่] แยก Source สำหรับเสียงบรรยากาศ

    [Header("SFX - Gameplay")]
    public AudioClip anvilHitSound;
    public AudioClip sellSwordSound;

    [Header("SFX - Shop & UI")]
    public AudioClip buySuccessSound;
    public AudioClip buyFailSound;
    public AudioClip menuOpenSound;

    [Header("Ambient / BGM")]
    public AudioClip backgroundMusic;
    public AudioClip ambientPeople;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        // สั่งเล่นเพลงและเสียงบรรยากาศทันที
        PlayBGM(backgroundMusic);
        PlayAmbient(ambientPeople);
    }

    public void PlayAnvilHit() { sfxSource.PlayOneShot(anvilHitSound); }
    public void PlaySellSword() { sfxSource.PlayOneShot(sellSwordSound); }
    public void PlayBuySuccess() { uiSource.PlayOneShot(buySuccessSound); }
    public void PlayBuyFail() { uiSource.PlayOneShot(buyFailSound); }
    public void PlayMenuOpen() { uiSource.PlayOneShot(menuOpenSound); }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource == null) return;
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // [แก้ไขใหม่] ฟังก์ชันเล่นเสียงบรรยากาศให้ทำงานจริงๆ
    public void PlayAmbient(AudioClip clip)
    {
        if (clip == null || ambientSource == null) return;
        ambientSource.clip = clip;
        ambientSource.loop = true; // ตั้งให้วนลูปตลอดเวลา
        ambientSource.volume = 0.2f; // ตั้งให้เบากว่าเพลงปกติ (ปรับเลขได้ตามชอบ)
        ambientSource.Play();
    }
}
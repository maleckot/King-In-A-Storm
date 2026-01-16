using UnityEngine;

public class AudioManager : MonoBehaviour {
    public static AudioManager Instance;

    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;


    [Header("Scene BGM")]
    [SerializeField] public AudioClip mainMenuBGM;
    [SerializeField] public AudioClip loadoutBGM;
    [SerializeField] public AudioClip gamemodeSelectBGM;
    [SerializeField] public AudioClip abyzathBGM;
    [SerializeField] public AudioClip nekrotharBGM;
    [SerializeField] public AudioClip evergaleBGM;
    [SerializeField] public AudioClip utopiaBGM;
    [SerializeField] public AudioClip lvlUpPanelBGM;
    [SerializeField] public AudioClip victoryPanelBGM;
    [SerializeField] public AudioClip gameoverPanelBGM;

    [Header("SFX Clips")]
    [SerializeField] public AudioClip buttonClickSFX;
    [SerializeField] public AudioClip exitButtonSFX;
    [SerializeField] public AudioClip equipButtonSFX;
    [SerializeField] public AudioClip unlockupgradeButtonSFX;
    [SerializeField] public AudioClip startButtonSFX;
    [SerializeField] public AudioClip lvlUpSFX;
    [SerializeField] public AudioClip lvlUpAbilitySFX;
    [SerializeField] public AudioClip lvlUpSelectSFX;
    [SerializeField] public AudioClip damageHitSFX;
    [SerializeField] public AudioClip explosionSFX;
    [SerializeField] public AudioClip healthSFX;
    [SerializeField] public AudioClip deathSFX;
    [SerializeField] public AudioClip enemyHitSFX;
    [SerializeField] public AudioClip axeSFX;
    [SerializeField] public AudioClip boomerangSFX;
    [SerializeField] public AudioClip whipSFX;
    [SerializeField] public AudioClip swordSFX;
    [SerializeField] public AudioClip itemPickUpSFX;
    [SerializeField] public AudioClip abilityHitSFX;

    public const string BgmVolumeKey = "BGMVolume";
    public const string SfxVolumeKey = "SFXVolume";

    private void Awake() {
        // Singleton pattern to ensure only one AudioManager exists
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }

        // Initialize volume settings from PlayerPrefs
        bgmAudioSource.volume = PlayerPrefs.GetFloat(BgmVolumeKey, 1.0f);
        sfxAudioSource.volume = PlayerPrefs.GetFloat(SfxVolumeKey, 1.0f);
    }

    public void SetBGMVolume(float volume) {
        if (bgmAudioSource != null) {
            bgmAudioSource.volume = volume;
            PlayerPrefs.SetFloat(BgmVolumeKey, volume);
        }
    }

    public void SetSFXVolume(float volume) {
        if (sfxAudioSource != null) {
            sfxAudioSource.volume = volume;
            PlayerPrefs.SetFloat(SfxVolumeKey, volume);
        }
    }

    public void PlayBGM(AudioClip clip) {
        if (bgmAudioSource != null && clip != null) {
            bgmAudioSource.clip = clip;
            bgmAudioSource.loop = true; // Ensure looping for BGM
            bgmAudioSource.Play();
        }
    }

    public void StopBGM() {
        if (bgmAudioSource != null) {
            bgmAudioSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip) {
        if (sfxAudioSource != null && clip != null) {
            sfxAudioSource.PlayOneShot(clip);
        }
    }

}

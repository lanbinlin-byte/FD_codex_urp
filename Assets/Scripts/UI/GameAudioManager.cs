using System.Collections.Generic;
using System.Runtime.InteropServices;
using FlightDreamer.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.UI
{
    public class GameAudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource soundEffectSource;

        [Header("Music")]
        [SerializeField] private AudioClip homeMusic;
        [SerializeField] private AudioClip buildAndShopMusic;
        [SerializeField] private AudioClip flightMusic;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.55f;
        [SerializeField] private float musicFadeSeconds = 0.4f;

        [Header("Button Sound")]
        [SerializeField] private AudioClip buttonClickSound;
        [SerializeField, Range(0f, 1f)] private float buttonClickVolume = 0.75f;

        [Header("Existing Settings UI")]
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Slider soundVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;

        private readonly HashSet<Button> boundButtons = new HashSet<Button>();
        private AudioClip requestedMusic;
        private bool musicEnabled = true;
        private bool soundEnabled = true;
        private bool changingMusic;
        private float currentMusicVolume;
        private float currentSoundVolume;

        private const string MusicEnabledKey = "FlightDreamer.MusicEnabled";
        private const string SoundEnabledKey = "FlightDreamer.SoundEnabled";
        private const string MusicVolumeKey = "FlightDreamer.MusicVolume";
        private const string SoundVolumeKey = "FlightDreamer.SoundVolume";

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void FlightDreamer_ActivateAudioSession();
#endif

        private void Awake()
        {
            musicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) != 0;
            soundEnabled = PlayerPrefs.GetInt(SoundEnabledKey, 1) != 0;
            currentMusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, musicVolume);
            currentSoundVolume = PlayerPrefs.GetFloat(SoundVolumeKey, buttonClickVolume);
            ActivateAudioOutput();
            PreloadAudioClips();
            ConfigureSources();
            BindSettingsToggles();
            BindVolumeSliders();
            BindSceneButtons();
        }

        private void OnEnable()
        {
            MainPageController.PageChanged += HandlePageChanged;
            AudioSettings.OnAudioConfigurationChanged += HandleAudioConfigurationChanged;
        }

        private void Start()
        {
            HandlePageChanged(MainPageController.ActivePage);
        }

        private void OnDisable()
        {
            MainPageController.PageChanged -= HandlePageChanged;
            AudioSettings.OnAudioConfigurationChanged -= HandleAudioConfigurationChanged;
        }

        private void Update()
        {
            UpdateMusicFade();
        }

        private void ConfigureSources()
        {
            if (musicSource != null)
            {
                musicSource.playOnAwake = false;
                musicSource.loop = true;
                musicSource.spatialBlend = 0f;
                musicSource.mute = false;
                musicSource.ignoreListenerPause = true;
                musicSource.volume = 0f;
            }

            if (soundEffectSource != null)
            {
                soundEffectSource.playOnAwake = false;
                soundEffectSource.loop = false;
                soundEffectSource.spatialBlend = 0f;
                soundEffectSource.mute = false;
                soundEffectSource.ignoreListenerPause = true;
                soundEffectSource.volume = 1f;
            }
        }

        private void PreloadAudioClips()
        {
            LoadAudioClip(homeMusic);
            LoadAudioClip(buildAndShopMusic);
            LoadAudioClip(flightMusic);
            LoadAudioClip(buttonClickSound);
        }

        private static void LoadAudioClip(AudioClip clip)
        {
            if (clip != null && clip.loadState == AudioDataLoadState.Unloaded)
            {
                clip.LoadAudioData();
            }
        }

        private void ActivateAudioOutput()
        {
            AudioListener.pause = false;
            AudioListener.volume = 1f;
#if UNITY_IOS && !UNITY_EDITOR
            FlightDreamer_ActivateAudioSession();
#endif
        }

        private void HandleAudioConfigurationChanged(bool deviceWasChanged)
        {
            ActivateAudioOutput();
            PreloadAudioClips();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                ResumeAudioAfterInterruption();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                ResumeAudioAfterInterruption();
            }
        }

        private void ResumeAudioAfterInterruption()
        {
            ActivateAudioOutput();
            PreloadAudioClips();

            if (musicEnabled && musicSource != null && musicSource.clip != null)
            {
                musicSource.UnPause();
                if (!musicSource.isPlaying && musicSource.clip.loadState == AudioDataLoadState.Loaded)
                {
                    musicSource.Play();
                }
            }
        }

        private void BindSettingsToggles()
        {
            if (soundToggle != null)
            {
                soundToggle.SetIsOnWithoutNotify(soundEnabled);
                soundToggle.onValueChanged.AddListener(SetSoundEnabled);
            }

            if (musicToggle != null)
            {
                musicToggle.SetIsOnWithoutNotify(musicEnabled);
                musicToggle.onValueChanged.AddListener(SetMusicEnabled);
            }
        }

        private void BindVolumeSliders()
        {
            if (soundVolumeSlider != null)
            {
                soundVolumeSlider.SetValueWithoutNotify(currentSoundVolume);
                soundVolumeSlider.onValueChanged.AddListener(SetSoundVolume);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.SetValueWithoutNotify(currentMusicVolume);
                musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
            }
        }

        private void BindSceneButtons()
        {
            Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < buttons.Length; i++)
            {
                Button button = buttons[i];
                if (button == null || !boundButtons.Add(button))
                {
                    continue;
                }

                button.onClick.AddListener(PlayButtonClick);
            }
        }

        private void HandlePageChanged(GamePage page)
        {
            BindSceneButtons();
            AudioClip pageMusic;
            switch (page)
            {
                case GamePage.Flight:
                    pageMusic = flightMusic;
                    break;
                case GamePage.Build:
                case GamePage.Shop:
                    pageMusic = buildAndShopMusic;
                    break;
                default:
                    pageMusic = homeMusic;
                    break;
            }

            RequestMusic(pageMusic);
        }

        private void RequestMusic(AudioClip clip)
        {
            if (clip == null || musicSource == null)
            {
                return;
            }

            LoadAudioClip(clip);
            requestedMusic = clip;
            changingMusic = musicSource.clip != requestedMusic;
            if (!changingMusic && musicEnabled && !musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }

        private void UpdateMusicFade()
        {
            if (musicSource == null)
            {
                return;
            }

            float fadeSpeed = Mathf.Max(0.1f, musicVolume) / Mathf.Max(0.01f, musicFadeSeconds);
            if (!musicEnabled)
            {
                musicSource.volume = Mathf.MoveTowards(musicSource.volume, 0f, fadeSpeed * Time.unscaledDeltaTime);
                if (musicSource.volume <= 0.001f && musicSource.isPlaying)
                {
                    musicSource.Pause();
                }

                return;
            }

            if (changingMusic)
            {
                if (requestedMusic == null || requestedMusic.loadState == AudioDataLoadState.Failed)
                {
                    changingMusic = false;
                    return;
                }

                if (requestedMusic.loadState != AudioDataLoadState.Loaded)
                {
                    LoadAudioClip(requestedMusic);
                    return;
                }

                musicSource.volume = Mathf.MoveTowards(musicSource.volume, 0f, fadeSpeed * Time.unscaledDeltaTime);
                if (musicSource.volume <= 0.001f)
                {
                    musicSource.clip = requestedMusic;
                    musicSource.Play();
                    changingMusic = false;
                }

                return;
            }

            if (!musicSource.isPlaying && musicSource.clip != null)
            {
                musicSource.UnPause();
                if (!musicSource.isPlaying)
                {
                    musicSource.Play();
                }
            }

            musicSource.volume = Mathf.MoveTowards(musicSource.volume, currentMusicVolume, fadeSpeed * Time.unscaledDeltaTime);
        }

        private void PlayButtonClick()
        {
            if (soundEnabled && soundEffectSource != null && buttonClickSound != null)
            {
                soundEffectSource.PlayOneShot(buttonClickSound, currentSoundVolume);
            }
        }

        private void SetMusicVolume(float value)
        {
            currentMusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicVolumeKey, currentMusicVolume);
            PlayerPrefs.Save();
        }

        private void SetSoundVolume(float value)
        {
            currentSoundVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SoundVolumeKey, currentSoundVolume);
            PlayerPrefs.Save();
        }

        private void SetMusicEnabled(bool enabled)
        {
            musicEnabled = enabled;
            PlayerPrefs.SetInt(MusicEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void SetSoundEnabled(bool enabled)
        {
            soundEnabled = enabled;
            PlayerPrefs.SetInt(SoundEnabledKey, enabled ? 1 : 0);
            PlayerPrefs.Save();
            if (enabled)
            {
                PlayButtonClick();
            }
        }
    }
}

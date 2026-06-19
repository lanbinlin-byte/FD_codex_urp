using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace FlightDreamer.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RawImage))]
    [RequireComponent(typeof(VideoPlayer))]
    public sealed class HomeVideoBackground : MonoBehaviour
    {
        [SerializeField] private VideoClip videoClip;
        [SerializeField] private RawImage targetImage;
        [SerializeField] private Image fallbackImage;
        [SerializeField] private bool playOnEnable = true;
        [SerializeField] private bool loop = true;
        [SerializeField] private bool muteAudio = true;

        private VideoPlayer videoPlayer;

        private void Awake()
        {
            BindComponents();
            ConfigureVideoPlayer();
            SetVideoVisible(false);
        }

        private void OnEnable()
        {
            BindComponents();
            ConfigureVideoPlayer();

            if (playOnEnable)
            {
                Play();
            }
        }

        private void OnDisable()
        {
            if (videoPlayer != null)
            {
                videoPlayer.Stop();
            }
        }

        public void Configure(VideoClip newVideoClip, RawImage newTargetImage, Image newFallbackImage)
        {
            videoClip = newVideoClip;
            targetImage = newTargetImage;
            fallbackImage = newFallbackImage;
            BindComponents();
            ConfigureVideoPlayer();
            SetVideoVisible(false);
        }

        public void Play()
        {
            if (videoPlayer == null || videoClip == null)
            {
                return;
            }

            if (videoPlayer.isPrepared)
            {
                ApplyVideoTexture();
                videoPlayer.Play();
                return;
            }

            videoPlayer.Prepare();
        }

        private void BindComponents()
        {
            if (targetImage == null)
            {
                targetImage = GetComponent<RawImage>();
            }

            if (fallbackImage == null)
            {
                fallbackImage = GetComponent<Image>();
            }

            if (videoPlayer == null)
            {
                videoPlayer = GetComponent<VideoPlayer>();
            }

            if (targetImage != null)
            {
                targetImage.raycastTarget = false;
            }

            if (fallbackImage != null)
            {
                fallbackImage.raycastTarget = false;
            }
        }

        private void ConfigureVideoPlayer()
        {
            if (videoPlayer == null)
            {
                return;
            }

            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = loop;
            videoPlayer.source = VideoSource.VideoClip;
            videoPlayer.clip = videoClip;
            videoPlayer.renderMode = VideoRenderMode.APIOnly;
            videoPlayer.audioOutputMode = muteAudio ? VideoAudioOutputMode.None : VideoAudioOutputMode.Direct;
            videoPlayer.prepareCompleted -= HandlePrepared;
            videoPlayer.prepareCompleted += HandlePrepared;
        }

        private void HandlePrepared(VideoPlayer source)
        {
            ApplyVideoTexture();
            source.Play();
        }

        private void ApplyVideoTexture()
        {
            if (targetImage != null && videoPlayer != null)
            {
                targetImage.texture = videoPlayer.texture;
                SetVideoVisible(true);
            }
        }

        private void SetVideoVisible(bool visible)
        {
            if (targetImage != null)
            {
                targetImage.enabled = visible;
            }

            if (fallbackImage != null)
            {
                fallbackImage.enabled = !visible;
            }
        }
    }
}

using UnityEngine;
using Zenject;

[RequireComponent(typeof(AudioSource))]
public sealed class MusicManager : MonoBehaviour {
    private const string PLAYER_PREFS_MUSIC_VOLUME = "MusicVolume";

    private AudioSource _audioSource;
    private float _volume = .3f;
    private SongConfigs _config;

    [Inject]
    public void Construct(SongConfigs config) {
        _config = config;
    }

    private void Awake() {
        _audioSource = GetComponent<AudioSource>();

        _volume = PlayerPrefs.GetFloat(PLAYER_PREFS_MUSIC_VOLUME, .1f);
        _audioSource.volume = _volume;
    }

    public void Play(string id) {

        if (id == "MainMenu" || id == "Gameplay") {

            if (_config.TryGetAudioClipById(id, out AudioClip clip) == true) {
                Stop();

                _audioSource.loop = true;
                _audioSource.clip = clip;
                _audioSource.Play();
            }
        }

        if (id == "Win" || id == "Lose") {

            if (_config.TryGetAudioClipById(id, out AudioClip clip) == true) {
                Stop();

                _audioSource.loop = false;
                _audioSource.PlayOneShot(clip);
            }
        }
    }

    public void Pause() {
        _audioSource.Pause();
    }

    public void Stop() {
        _audioSource.clip = null;
        _audioSource.Stop();
    }

    #region VolumeSettings
    public void ChangeVolume() {
        _volume += .1f;
        if (_volume > 1f) {
            _volume = 0f;
        }
        _audioSource.volume = _volume;

        PlayerPrefs.SetFloat(PLAYER_PREFS_MUSIC_VOLUME, _volume);
        PlayerPrefs.Save();
    }

    public float GetVolume() {
        return _volume;
    }
    #endregion
}

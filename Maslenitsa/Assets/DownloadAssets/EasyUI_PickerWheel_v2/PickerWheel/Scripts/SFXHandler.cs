using System;
using UnityEngine;

namespace EasyUI.PickerWheelUI {
    public sealed class SFXHandler : MonoBehaviour {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _tickAudioClip;
        [SerializeField, Range(0f, 1f)] private float _volume = .5f;
        [SerializeField, Range(-3f, 3f)] private float _pitch = 1f;

        public void Init() {
            _audioSource.volume = _volume;
            _audioSource.pitch = _pitch;
        }

        public void Play() {
            _audioSource.PlayOneShot(_tickAudioClip);
        }
    }
}
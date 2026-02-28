using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public sealed class SongConfigs {

    [field: SerializeField] public List<SongConfig> Songs;

    public bool TryGetAudioClipById(string id, out AudioClip clip) {

        for (int i = 0; i < Songs.Count; i++) {
            var iSong = Songs[i];

            if (iSong.Id == id) {
                clip = iSong.Clip;
                return true;
            }
        }

        clip = null;
        return false;
    }

    [System.Serializable]
    public struct SongConfig {
        public string Id;
        public AudioClip Clip;
    }
}
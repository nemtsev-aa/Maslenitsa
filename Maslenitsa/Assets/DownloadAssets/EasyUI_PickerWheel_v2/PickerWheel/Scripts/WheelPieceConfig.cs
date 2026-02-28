using System;
using UnityEngine;

namespace EasyUI.PickerWheelUI {

    [Serializable]
    public sealed class WheelPieceConfig {
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public string Label { get; private set; }

        [Tooltip("Reward amount")]
        [field: SerializeField] public int Amount { get; private set; }

        public float Chance => _chance;
       
        [Tooltip("Probability in %"), Range(0f, 100f)]
        [SerializeField] private float _chance; 
    }
}

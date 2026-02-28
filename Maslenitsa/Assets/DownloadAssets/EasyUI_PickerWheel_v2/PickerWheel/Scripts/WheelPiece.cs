using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EasyUI.PickerWheelUI {

    [Serializable]
    public sealed class WheelPiece : MonoBehaviour {
        [field: SerializeField] public RectTransform Holder { get; private set; }
        public int Index { get; private set; }
        public double Weight { get; private set; } = 0f;
        public WheelPieceConfig Config { get; private set; }

        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _amount; 

        public void Init(WheelPieceConfig config) {
            Config = config;

            _icon.sprite = config.Icon;
            _label.text = config.Label;
            //_amount.text = $"{config.Amount}";
        }

        public void SetWeight(double accumulatedWeight) {
            Weight = accumulatedWeight;
        }

        public void SetIndex(int i) {
            Index = i;
        }
    }
}

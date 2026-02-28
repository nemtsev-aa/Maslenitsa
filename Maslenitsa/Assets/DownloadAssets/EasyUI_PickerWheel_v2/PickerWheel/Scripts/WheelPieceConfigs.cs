using System;
using System.Collections.Generic;
using UnityEngine;

namespace EasyUI.PickerWheelUI {

    [Serializable]
    public sealed class WheelPieceConfigs {
        [field: SerializeField] public List<WheelPieceConfig> Configs { get; private set; }
    }
}

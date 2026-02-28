using UnityEngine;

public sealed class GameplayUI : MonoBehaviour {
    [field: SerializeField] public GameProcessUI GameProcessUI { get; private set; }
    [field: SerializeField] public WinPanel WinPanel { get; private set; }
    [field: SerializeField] public LosePanel LosePanel { get; private set; }
}

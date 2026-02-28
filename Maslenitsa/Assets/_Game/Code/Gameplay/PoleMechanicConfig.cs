using UnityEngine;

[CreateAssetMenu(
    fileName = nameof(PoleMechanicConfig),
    menuName = "MechanicConfigs/" + nameof(PoleMechanicConfig)
)]
public sealed class PoleMechanicConfig: ScriptableObject {
    [field: SerializeField] public float ClimbSpeed { get; private set; } = 3f;
    [field: SerializeField] public float SlipIncreaseRate { get; private set; } = 20f;
    [field: SerializeField] public float SlipDecreaseRate { get; private set; } = 15f;
    [field: SerializeField] public float MaxSlip { get; private set; } = 100f;
    [field: SerializeField] public float FallHeight { get; private set; } = 5f;
    [field: SerializeField] public float FinishLine { get; private set; } = 18f;
    [field: SerializeField] public float MaxFallCount { get; private set; } = 3f;
}

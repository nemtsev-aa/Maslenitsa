using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PoleInputService : IPoleInputService {
    public event Action OnClimbStart;
    public event Action OnClimbEnd;
    public bool IsClimbing { get; private set; }

    private InputAction _climbAction;

    public PoleInputService() {
        // Загрузка ассета из Resources или прямая ссылка
        var asset = Resources.Load<InputActionAsset>("GameInput");
        _climbAction = asset.FindActionMap("PoleGame").FindAction("Climb");

        _climbAction.started += ctx => {
            IsClimbing = true;
            OnClimbStart?.Invoke();
        };

        _climbAction.canceled += ctx => {
            IsClimbing = false;
            OnClimbEnd?.Invoke();
        };
    }

    public void Enable() => _climbAction.Enable();
    public void Disable() => _climbAction.Disable();
}

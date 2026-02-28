using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class PoleClimber : MonoBehaviour {
    [SerializeField] private float climbSpeed = 2f;
    [SerializeField] private float slipSpeed = 1f;
    [SerializeField] private float maxSlipThreshold = 100f;
    [SerializeField] private Transform targetPosition; // Верх столба

    private float _currentHeight = 0f;
    private float _slipValue = 0f;
    private bool _isClimbing = false;
    private bool _isGameEnded = false;

    // Input Action (настроить в Input Asset: Tap/Start + Hold/Cancel)
    private InputAction _climbAction;

    [Inject]
    private void Construct(PlayerInput input) // Пример внедрения Input
    {
        _climbAction = input.actions["Climb"];
    }

    private void OnEnable() => _climbAction.Enable();
    private void OnDisable() => _climbAction.Disable();

    private void Start() {
        // Запуск игрового цикла через UniTask
        GameLoop().Forget();
    }

    private async UniTask GameLoop() {
        while (!_isGameEnded) {
            // Логика обновления позиции
            if (_isClimbing) {
                _currentHeight += climbSpeed * Time.deltaTime;
                _slipValue += 15f * Time.deltaTime; // Быстро накапливаем скольжение
            }
            else {
                // Если не держимся - сползаем
                _currentHeight -= slipSpeed * Time.deltaTime;
                _slipValue -= 10f * Time.deltaTime; // Восстанавливаем сцепление
            }

            // Ограничения
            _slipValue = Mathf.Clamp(_slipValue, 0, maxSlipThreshold);
            _currentHeight = Mathf.Max(0, _currentHeight);

            // Проверка на срыв
            if (_slipValue >= maxSlipThreshold) {
                await OnSlipDown();
            }

            // Проверка победы
            if (_currentHeight >= targetPosition.position.y) 
                OnWin();

            // Визуализация (DoTween для плавности камеры или персонажа)
            transform.position = new Vector3(transform.position.x, _currentHeight, transform.position.z);

            await UniTask.Yield();
        }
    }

    // Обработка ввода через события Input System
    public void OnClimbStart(InputAction.CallbackContext context) {
        
        if (context.started)
            _isClimbing = true;

        if (context.canceled)
            _isClimbing = false;
    }

    private async UniTask OnSlipDown() {
        _isClimbing = false;
        // Эффект тряски и быстрого падения
        transform.DOShakePosition(0.5f, 0.5f, 10, 90, false, true);
        float startPos = _currentHeight;
        _currentHeight = 0; // Сброс вниз

        // Анимация падения через DoTween
        await DOVirtual.Float(startPos, 0, 1f, val => {
            _currentHeight = val;
            transform.position = new Vector3(transform.position.x, val, transform.position.z);
        }).AsyncWaitForCompletion();

        _slipValue = 0;
    }

    private void OnWin() {
        _isGameEnded = true;
        Debug.Log("Приз получен!");
        // Тут запуск конфетти или переход на следующий уровень
    }
}

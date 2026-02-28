using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using UnityEngine;
using Zenject;

public class PoleMechanic : IDisposable {
    private readonly PoleMechanicConfig _config;
    private readonly IPoleInputService _inputService;
    private readonly GameProcessUI _gameProcessPanel;
    private readonly LosePanel _losePanel;
    private readonly WinPanel _winPanel;
    private readonly MusicManager _musicManager;

    private float ClimbSpeed => _config.ClimbSpeed;
    private float SlipIncreaseRate => _config.SlipIncreaseRate;
    private float SlipDecreaseRate => _config.SlipDecreaseRate;
    private float MaxSlip => _config.MaxSlip;
    private float FallHeight => _config.FallHeight;
    private float FinishLine => _config.FinishLine;

    private float _currentHeight = 0f;
    private float _previousHeight;
    private float _currentSlip = 0f;
    private bool _isGameActive = false;

    private CancellationTokenSource _cts;
    private Character _currentCharacter;
    private Transform _playerTransform;
    private Camera _gameCamera;

    private int _currentFallCount = 0;

    [Inject]
    public PoleMechanic(PoleMechanicConfig config,
                        IPoleInputService inputService,
                        GameProcessUI gameProcess,
                        LosePanel losePanel,
                        WinPanel winPanel,
                        MusicManager musicManager) {

        _config = config;
        _inputService = inputService;
        _gameProcessPanel = gameProcess;
        _losePanel = losePanel;
        _winPanel = winPanel;
        _musicManager = musicManager;
    }

    public void SetPlayer(Character player) {
        _currentCharacter = player;
        _playerTransform = player.transform;
        _gameCamera = Camera.main;
    }

    public void Initialize() {
        _cts = new CancellationTokenSource();
    }

    public void Start() {
        _inputService.Enable();
        _musicManager.Play("Gameplay");

        StartGameLoop().Forget();
    }

    public void Stop() {
        _inputService.Disable();
        _isGameActive = false;
    }

    public void Reset() {
        _currentSlip = 0;
        _currentHeight = 0;
        _currentFallCount = 0;  

        _gameProcessPanel.UpdateHeightBar(_currentHeight / FinishLine);
        _gameProcessPanel.UpdateSlipOverlay(_currentSlip / MaxSlip);
        _gameProcessPanel.UpdateSlipBar(_currentSlip / MaxSlip);

        _currentCharacter.AnimatorHandler.SetClimpState(false);
    }

    private async UniTask StartGameLoop() {
        _isGameActive = true;

        while (_isGameActive) {

            if (_inputService.IsClimbing) {
                _currentHeight += ClimbSpeed * Time.deltaTime;
                _currentSlip += SlipIncreaseRate * Time.deltaTime;

                //Debug.Log($"[DEBUG] Slip: {_currentSlip}/{MaxSlip} = {_currentSlip / MaxSlip:P0}");


                if (_currentSlip >= MaxSlip)
                    await OnSlipDown();

                //if (_currentSlip > 50f && _playerTransform != null)
                //    _playerTransform.DOShakePosition(0.1f, 0.05f, 10, 90, false, true);
            }
            else {
                _currentHeight -= (ClimbSpeed * 0.3f) * Time.deltaTime;
                _currentSlip -= SlipDecreaseRate * Time.deltaTime;
            }

            _currentSlip = Mathf.Clamp(_currentSlip, 0, MaxSlip);
            _currentHeight = Mathf.Max(0, _currentHeight);

            _currentCharacter.AnimatorHandler.SetClimpState(_previousHeight < _currentHeight);
            _previousHeight = _currentHeight;

            _gameProcessPanel.UpdateHeightBar(_currentHeight / FinishLine);
            _gameProcessPanel.UpdateSlipOverlay(_currentSlip / MaxSlip);
            _gameProcessPanel.UpdateSlipBar(_currentSlip / MaxSlip);

            HandleCameraShake(_currentSlip / MaxSlip);

            if (_playerTransform != null) {
                _playerTransform.position = new Vector3(_playerTransform.position.x, _currentHeight, _playerTransform.position.z);
            }

            if (_currentSlip >= MaxSlip) {
                _currentCharacter.AnimatorHandler.SetClimpState(false);
                await OnSlipDown();
            }

            if (_currentHeight >= FinishLine) {
                _currentCharacter.AnimatorHandler.SetClimpState(false);
                OnWin();
            }

            await UniTask.Yield(PlayerLoopTiming.Update, _cts.Token);
        }
    }

    private void HandleCameraShake(float slipRatio) {
        
        if (_gameCamera == null)
            return;

        // Пороги тряски
        if (slipRatio > 0.8f) {
            // Критическая усталость: сильная тряска
            if (!_gameCamera.transform.localPosition.Equals(Vector3.zero)) {
                // Если тряска ещё не запущена - запускаем
                _gameCamera.transform.DOShakePosition(0.1f, new Vector3(0.15f, 0.15f, 0), 30, 90, false, true)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetUpdate(true); // Важно: обновлять даже в Editor
            }
        }
        else if (slipRatio > 0.5f) {
            // Предупреждение: лёгкая тряска
            _gameCamera.transform.DOShakePosition(0.15f, new Vector3(0.05f, 0.05f, 0), 20, 90, false, true)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }
        else {
            // Нормальное состояние: останавливаем тряску и возвращаем камеру
            DOTween.Kill(_gameCamera.transform);
            _gameCamera.transform.DOLocalMove(Vector3.zero, 0.2f).SetEase(Ease.OutQuad);
        }
    }

    private async UniTask OnSlipDown() {
        _inputService.Disable();

        if (_playerTransform == null)
            return;

        // 1. Вспышка оверлея
        _gameProcessPanel.FlashOverlayOnSlip();

        // 2. Резкий удар камеры вниз
        Vector3 originalCamPos = _gameCamera.transform.localPosition;
        _gameCamera.transform.DOShakePosition(0.4f, new Vector3(0.3f, 0.5f, 0.2f), 40, 90, false, true);

        // 3. Анимация падения игрока
        _currentCharacter.AnimatorHandler.SetClimpState(false);

        float startHeight = _currentHeight;
        float fallDistance = Mathf.Max(10f, _currentHeight * 0.4f);
        float targetHeight = Mathf.Max(0, _currentHeight - fallDistance);

        await DOVirtual.Float(startHeight, targetHeight, 0.6f, val => {
            _currentHeight = val;
            _playerTransform.position = new Vector3(_playerTransform.position.x, val, _playerTransform.position.z);
        }).AsyncWaitForCompletion();

        // 4. Сброс параметров
        _currentSlip = 0;

        // 5. Возврат камеры в нормальное состояние
        DOTween.Kill(_gameCamera.transform);
        _gameCamera.transform.DOLocalMove(Vector3.zero, 0.3f).SetEase(Ease.OutBack);

        await UniTask.Delay(500);
        _inputService.Enable();

        _currentFallCount++;

        if (_currentFallCount >= _config.MaxFallCount) 
            OnLose();
    }

    private void OnWin() {
        _isGameActive = false;
        _inputService.Disable();

        if (_playerTransform != null)
            _playerTransform.DOScale(1.2f, 0.3f).SetLoops(3, LoopType.Yoyo);

        _gameProcessPanel.ResetPanel();
        _winPanel.Show();
        _musicManager.Play("Win");
    }

    private void OnLose() {

        _isGameActive = false;
        _inputService.Disable();
        _gameProcessPanel.ResetPanel();

        _losePanel.Show();
        _musicManager.Play("Lose");
    }

    public void Dispose() {
        _cts = null;
        _inputService.Disable();
    }
}

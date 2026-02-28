using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class GameProcessUI : MonoBehaviour, IDisposable {
    public event Action MainMenuButtonClicked;

    [Header("Height Progress")]
    [SerializeField] private Slider _heightSlider;
    [SerializeField] private TMP_Text _heightLabel;

    [Header("Slip Overlay (Full Screen)")]
    [SerializeField] private Image _slipOverlay;
    [SerializeField] private Gradient _slipGradient;

    [Header("Slip Bar (Classic UI)")] 
    [SerializeField] private Slider _slipBar;
    [SerializeField] private Image _slipBarFill;
    [SerializeField] private RectTransform _slipBarContainer; // Для анимации размера
    [SerializeField] private Gradient _slipBarGradient;       // Цвета для слайдера

    [Header("Slip Bar Animation Settings")]
    [SerializeField] private float pulseScaleAmount = 1.15f;   // Насколько увеличивать при пульсации
    [SerializeField] private float pulseDuration = 0.15f;      // Скорость пульсации
    [SerializeField] private float criticalThreshold = 0.75f;  // Порог критической усталости

    [Header("Overlay Settings")]
    [SerializeField] private float overlayFadeSpeed = 0.15f;
    [SerializeField] private float maxOverlayAlpha = 0.6f;
    
    [Header("Navigation")]
    [SerializeField] private Button _mainMenu;

    private float _currentOverlayAlpha = 0f;
    private Sequence _overlayPulseSequence;
    private Sequence _slipBarPulseSequence; // <-- Для пульсации слайдера
    private bool _isSlipBarPulsing = false;
    private Vector3 _slipBarDefaultPosition;
    private UnityAction _onMainMenuClickedHandler;

    public void Show() {

        if (gameObject.activeSelf == true) 
            return;
              
        gameObject.SetActive(true);

        // Инициализация оверлея
        if (_slipOverlay != null) {
            _slipOverlay.gameObject.SetActive(true);
            SetOverlayAlpha(0f);
        }

        // Инициализация градиента оверлея
        if (_slipGradient == null) {
            _slipGradient = new Gradient();
            _slipGradient.SetKeys(
                new GradientColorKey[] {
                    new GradientColorKey(Color.clear, 0f),
                    new GradientColorKey(new Color(1f, 0.3f, 0.3f), 1f)
                },
                new GradientAlphaKey[] {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(maxOverlayAlpha, 1f)
                }
            );
        }

        // Инициализация слайдера усталости
        if (_slipBar != null) {
            _slipBar.value = 0f;

            if (_slipBarFill != null)
                _slipBarFill.color = _slipBarGradient?.Evaluate(0f) ?? Color.green;

            _slipBarDefaultPosition = _slipBar.transform.localPosition;
        }

        // Градиент слайдера по умолчанию
        if (_slipBarGradient == null) {
            _slipBarGradient = new Gradient();
            _slipBarGradient.SetKeys(
                new GradientColorKey[] {
                    new GradientColorKey(Color.green, 0f),
                    new GradientColorKey(Color.yellow, 0.5f),
                    new GradientColorKey(Color.red, 1f)
                },
                new GradientAlphaKey[] {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 1f)
                }
            );
        }

        _onMainMenuClickedHandler = () => MainMenuButtonClicked?.Invoke();
        _mainMenu.onClick.AddListener(_onMainMenuClickedHandler);
    }

    public void Hide() {

        if(gameObject.activeSelf == true) {
            gameObject.SetActive(false);
        }
    }

    private void OnDestroy() {
        _overlayPulseSequence?.Kill();
        _slipBarPulseSequence?.Kill();
        DOTween.Kill(_slipOverlay);
        DOTween.Kill(_slipBarFill);
    }

    /// <summary>
    /// Обновляет оверлей усталости. slipValue: 0.0 .. 1.0
    /// </summary>
    public void UpdateSlipOverlay(float slipValue) {
        if (_slipOverlay == null) return;

        slipValue = Mathf.Clamp01(slipValue);

        float targetAlpha = 0f;
        Color targetColor = Color.clear;

        if (slipValue < 0.3f) {
            targetAlpha = 0f;
            targetColor = Color.clear;
        }
        else if (slipValue < 0.5f) {
            float t = Mathf.InverseLerp(0.3f, 0.5f, slipValue);
            targetAlpha = Mathf.Lerp(0f, 0.25f, t);
            targetColor = Color.Lerp(Color.clear, new Color(1f, 0.2f, 0.2f), t);
            targetColor.a = targetAlpha;
        }
        else {
            float t = Mathf.InverseLerp(0.5f, 1f, slipValue);
            targetAlpha = Mathf.Lerp(0.25f, maxOverlayAlpha, t);
            targetColor = Color.Lerp(new Color(1f, 0.2f, 0.2f), new Color(1f, 0f, 0f), t);
            targetColor.a = targetAlpha;
        }

        _currentOverlayAlpha = Mathf.Lerp(_currentOverlayAlpha, targetAlpha, Time.deltaTime * 8f);
        Color currentColor = _slipOverlay.color;
        currentColor.a = _currentOverlayAlpha;
        currentColor = Color.Lerp(currentColor, targetColor, 0.3f);
        _slipOverlay.color = currentColor;

        bool shouldPulse = slipValue > 0.75f;
        EnableOverlayPulse(shouldPulse, targetColor);
    }

    /// <summary>
    /// Обновляет классический слайдер усталости
    /// </summary>
    public void UpdateSlipBar(float slipValue) {
        if (_slipBar == null) return;

        slipValue = Mathf.Clamp01(slipValue);

        // Плавное обновление значения слайдера
        _slipBar.DOValue(slipValue, 0.1f);

        // Обновление цвета заливки
        if (_slipBarFill != null && _slipBarGradient != null) {
            Color targetColor = _slipBarGradient.Evaluate(slipValue);
            _slipBarFill.DOColor(targetColor, 0.15f);
        }

        // Обновление текста (если есть)
        // if (_slipLabel != null) _slipLabel.text = $"{Mathf.RoundToInt(slipValue * 100)}%";

        // Пульсация и изменение размера в критической зоне
        bool isCritical = slipValue >= criticalThreshold;
        HandleSlipBarAnimation(isCritical);
    }

    /// <summary>
    /// Управляет анимацией слайдера: пульсация + изменение размера
    /// </summary>
    private void HandleSlipBarAnimation(bool isCritical) {

        if (_slipBarContainer == null)
            return;

        if (isCritical && !_isSlipBarPulsing) {
            // Запускаем пульсацию
            _isSlipBarPulsing = true;

            _slipBarPulseSequence?.Kill();
            _slipBarPulseSequence = DOTween.Sequence();
            _slipBarPulseSequence.SetLoops(-1, LoopType.Yoyo).SetUpdate(true);

            // Пульсация размера (Scale)
            _slipBarPulseSequence.Join(
                _slipBarContainer.DOScale(Vector3.one * pulseScaleAmount, pulseDuration)
            );

            // Дополнительная пульсация цвета (опционально)
            if (_slipBarFill != null) {
                Color criticalColor = _slipBarGradient.Evaluate(1f);
                _slipBarPulseSequence.Join(
                    DOVirtual.Color(
                        _slipBarFill.color,
                        Color.white,
                        pulseDuration,
                        color => _slipBarFill.color = color
                    )
                );
            }

            // Лёгкая тряска самого слайдера
            _slipBar.transform.DOShakePosition(pulseDuration * 2, new Vector3(2, 0, 0), 20, 90, false, true)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }
        else if (!isCritical && _isSlipBarPulsing) {
            // Останавливаем анимацию и возвращаем нормальный вид
            _isSlipBarPulsing = false;
            _slipBarPulseSequence?.Kill();

            // Плавный возврат размера
            _slipBarContainer.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);

            // Остановка тряски
            DOTween.Kill(_slipBar.transform);
            _slipBar.transform.localPosition = _slipBarDefaultPosition;

            // Возврат цвета
            if (_slipBarFill != null && _slipBarGradient != null) {
                float currentValue = _slipBar.value;
                _slipBarFill.DOColor(_slipBarGradient.Evaluate(currentValue), 0.2f);
            }
        }
    }

    private void EnableOverlayPulse(bool enable, Color baseColor) {
        if (enable) {
            if (_overlayPulseSequence == null || !_overlayPulseSequence.IsActive()) {
                _overlayPulseSequence = DOTween.Sequence();
                _overlayPulseSequence.SetLoops(-1, LoopType.Yoyo).SetUpdate(true);

                _overlayPulseSequence.Append(
                    DOVirtual.Float(0f, 0.2f, 0.2f, deltaAlpha => {
                        if (_slipOverlay != null) {
                            Color c = baseColor;
                            c.a = Mathf.Clamp01(_currentOverlayAlpha + deltaAlpha);
                            _slipOverlay.color = c;
                        }
                    })
                );
            }
        }
        else if (_overlayPulseSequence != null) {
            _overlayPulseSequence.Kill();
            _overlayPulseSequence = null;
        }
    }

    public void UpdateHeightBar(float value) {
        _heightSlider?.DOValue(Mathf.Clamp01(value), 0.1f);
        if (_heightLabel != null)
            _heightLabel.text = $"{Mathf.RoundToInt(value * 100)}%";
    }

    public void FlashOverlayOnSlip() {
        if (_slipOverlay == null) return;

        Color flashColor = Color.red;
        flashColor.a = 0.8f;

        _slipOverlay.DOColor(flashColor, 0.1f)
            .OnComplete(() => {
                _currentOverlayAlpha = 0f;
                UpdateSlipOverlay(0f);
            });

        // Также мигаем слайдером при срыве
        if (_slipBarFill != null) {
            Color originalColor = _slipBarFill.color;
            _slipBarFill.DOColor(Color.white, 0.05f)
                .OnComplete(() => _slipBarFill.DOColor(originalColor, 0.1f));
        }
    }

    public void ResetPanel() {
        _slipOverlay?.DOFade(0f, 0.1f);

        // Сброс анимации слайдера при победе
        if (_slipBarContainer != null) {
            _slipBarPulseSequence?.Kill();
            _slipBarContainer.DOScale(Vector3.one, 0.3f);
        }

        gameObject.SetActive(false);
    }

    private void SetOverlayAlpha(float alpha) {
        if (_slipOverlay == null) return;
        Color c = _slipOverlay.color;
        c.a = alpha;
        _slipOverlay.color = c;
        _currentOverlayAlpha = alpha;
    }

    public void Dispose() {

        if (_onMainMenuClickedHandler != null)
            _mainMenu.onClick.RemoveListener(_onMainMenuClickedHandler);
    }
}
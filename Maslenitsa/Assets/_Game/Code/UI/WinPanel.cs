using DG.Tweening;
using EasyUI.PickerWheelUI;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class WinPanel : MonoBehaviour {
    public event Action ResumeButtonClicked;

    [SerializeField] private Button _uiSpinButton;
    [SerializeField] private TMP_Text _uiSpinButtonText;
    [SerializeField] private PickerWheel _pickerWheel;

    private bool _canSpin = true;

    public void Show() {
        gameObject.SetActive(true);

        transform.localScale = Vector3.zero;
        transform.DOScale(1, 0.5f).SetEase(Ease.OutBack);

        _uiSpinButtonText.text = "Получить приз!";
        _uiSpinButton.onClick.AddListener(OnSpinButtonClicked);

        UIButtonTweens.PulseButton(_uiSpinButton, duration: 1f, scaleAmount: 1.1f, loops: 5);
    }

    private void OnSpinButtonClicked() {

        if (_canSpin == true) {
            UIButtonTweens.StopPulseButton(_uiSpinButton);
            _uiSpinButtonText.text = "Ожидание приза";
            OnSpinStarted();
            
            return;
        }

        _canSpin = true;
        ResumeButtonClicked?.Invoke();
    }

    private void OnSpinStarted() {
        _uiSpinButton.interactable = false;

        _pickerWheel.SpinEnded += OnSpinEnded;
        _pickerWheel.Spin();
    }

    private void OnSpinEnded(WheelPiece piece) {
        _uiSpinButton.interactable = true;
        _canSpin = false;

        _uiSpinButtonText.text = "Продолжить";
        UIButtonTweens.PulseButton(_uiSpinButton, duration: 1f, scaleAmount: 1.1f, loops: 5);
        _pickerWheel.SpinEnded -= OnSpinEnded;

        Debug.Log($"{piece.Index} {piece.Config.Label} {piece.Config.Chance} %");
    }

    public void Hide() {
        gameObject.SetActive(false);

        _uiSpinButton.onClick.RemoveListener(OnSpinButtonClicked);
        _pickerWheel.SpinEnded -= OnSpinEnded;
    }
}



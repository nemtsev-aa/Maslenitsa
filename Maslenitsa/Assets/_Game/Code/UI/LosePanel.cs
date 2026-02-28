using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class LosePanel : MonoBehaviour {
    public event Action RestartButtonClicked;
    public event Action ExitButtonClicked;

    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _exitButton;

    private UnityAction _onRestartClickedHandler;
    private UnityAction _onExitClickedHandler;

    public void Show() {
        Debug.Log($"LosePanel Show");
        gameObject.SetActive(true);

        transform.localScale = Vector3.zero;
        transform.DOScale(1, 0.3f).SetEase(Ease.OutBack);

        _onRestartClickedHandler = () => RestartButtonClicked?.Invoke();
        _onExitClickedHandler = () => ExitButtonClicked?.Invoke();

        _restartButton.onClick.AddListener(_onRestartClickedHandler);
        _exitButton.onClick.AddListener(_onExitClickedHandler);

        UIButtonTweens.PulseButton(_restartButton, duration: 1f, scaleAmount: 1.05f, loops: -1);
    }

    public void Hide() {
        Debug.Log($"LosePanel Hide");
        gameObject.SetActive(false);

        if (_onRestartClickedHandler != null)
            _restartButton.onClick.RemoveListener(_onRestartClickedHandler);

        if (_onExitClickedHandler != null)
            _exitButton.onClick.RemoveListener(_onExitClickedHandler);
    }
}



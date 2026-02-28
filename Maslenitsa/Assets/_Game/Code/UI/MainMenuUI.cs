using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class MainMenuUI : MonoBehaviour {
    public event Action StartButtonClicked;
    public event Action ExitButtonClicked;

    [SerializeField] private Button _startButton;
    [SerializeField] private Button _exitButton;

    private UnityAction _onStartClickedHandler;
    private UnityAction _onExitClickedHandler;

    public void Show() {

        gameObject.SetActive(true);

        _onStartClickedHandler = () => StartButtonClicked?.Invoke();
        _onExitClickedHandler = () => ExitButtonClicked?.Invoke();

        _startButton.onClick.AddListener(_onStartClickedHandler);
        _exitButton.onClick.AddListener(_onExitClickedHandler);

        UIButtonTweens.PulseButton(_startButton, duration: 1f, scaleAmount: 1.05f, loops: -1);
    }

    public void Hide() {

        gameObject.SetActive(false);

        UIButtonTweens.StopPulseButton(_startButton);

        if (_onStartClickedHandler != null)
            _startButton.onClick.RemoveListener(_onStartClickedHandler);
        
        if (_onExitClickedHandler != null)
            _exitButton.onClick.RemoveListener(_onExitClickedHandler);
    }
}

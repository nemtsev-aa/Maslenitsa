using System;
using UnityEngine;
using Zenject;

public sealed class GameplayController : MonoBehaviour, IDisposable {
    [SerializeField] private Camera _gameplayCamera;
    [SerializeField] private GameObject _gameplayComponents;
    [SerializeField] private Character _player;

    private ApplicationController _appController;
    private PoleMechanic _mechanic;

    private GameplayUI _gameplayUI;
    private GameProcessUI _processUI;
    private LosePanel _losePanel;
    private WinPanel _winPanel;
    
    private bool _isActive = false;

    [Inject]
    public void Construct(PoleMechanic mechanic, GameplayUI gameplayUI) {
        _mechanic = mechanic;

        _gameplayUI = gameplayUI;

        _processUI = gameplayUI.GameProcessUI;
        _losePanel = gameplayUI.LosePanel;
        _winPanel = gameplayUI.WinPanel;
    }

    public void Init(ApplicationController applicationController) {
        _appController = applicationController;
    }

    public void ChangeState(bool state) {

        if (_isActive == state)
            return;

        _isActive = state;

        _gameplayCamera.gameObject.SetActive(_isActive);
        _gameplayCamera.enabled = _isActive;
        _gameplayComponents.SetActive(_isActive);
        _gameplayUI.gameObject.SetActive(_isActive);

        if (_isActive == true) {
            _processUI.Show();
            _processUI.MainMenuButtonClicked += SwitchToMainMenu;
            _losePanel.ExitButtonClicked += SwitchToMainMenu;

            _losePanel.RestartButtonClicked += RestartGameplay;
            _winPanel.ResumeButtonClicked += RestartGameplay;

            StartGameplay();
            return;
        }

        _processUI.Hide();
        StopGameplay();
        Dispose();
    }

    private void RestartGameplay() {
        _losePanel.Hide();
        _winPanel.Hide();
        _processUI.Show();

        _mechanic.Reset();
        _mechanic.Start();
    }

    private void StartGameplay() {

        if (_mechanic != null && _player != null) {
            _player.Init();
            _mechanic.SetPlayer(_player);
            _mechanic.Initialize();
            _mechanic.Start();
        }
    }

    private void StopGameplay() {
        _mechanic.Stop();
    }

    private void SwitchToMainMenu() {
        _losePanel.Hide();
        _winPanel.Hide();

        _mechanic.Reset();

        _appController.SetApplicationState(ApplicationController.AppStates.MainMenu);
    }

    public void Dispose() {
        StopGameplay();

        _processUI.MainMenuButtonClicked -= SwitchToMainMenu;
        _losePanel.ExitButtonClicked -= SwitchToMainMenu;
        
        _losePanel.RestartButtonClicked -= RestartGameplay;
        _winPanel.ResumeButtonClicked -= RestartGameplay;
    }
}

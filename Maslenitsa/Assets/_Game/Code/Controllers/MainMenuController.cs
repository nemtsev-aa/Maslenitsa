using System;
using UnityEngine;
using Zenject;
using AppStates = ApplicationController.AppStates;

public sealed class MainMenuController : MonoBehaviour, IDisposable {
    [SerializeField] private Camera _mainMenuCamera;
    [SerializeField] private MainMenuUI _mainMenuUI;

    private ApplicationController _appController;
    private MusicManager _musicManager;
    private bool _isActive = false;

    [Inject]
    public void Construct(MusicManager musicManager) {
        _musicManager = musicManager;
    }

    public void Init(ApplicationController applicationController) {
        _appController = applicationController;
    }

    public void ChangeState(bool state) {

        if (_isActive == state)
            return;

        _isActive = state; 

        if (_isActive == true) {
            _mainMenuCamera.gameObject.SetActive(_isActive);
            _mainMenuCamera.enabled = _isActive;
            
            _mainMenuUI.Show();
            _mainMenuUI.StartButtonClicked += OnStartButtonClicked;
            _mainMenuUI.ExitButtonClicked += OnExitButtonClicked;

            _musicManager.Play("MainMenu");

            return;
        }

        Dispose();
    }

    private void OnStartButtonClicked() {
        _isActive = false;

        _mainMenuCamera.gameObject.SetActive(_isActive);
        _mainMenuCamera.enabled = _isActive;
        _mainMenuUI.Hide();

        _appController.SetApplicationState(AppStates.Gameplay);
    }

    private void OnExitButtonClicked() {
        _appController.SetApplicationState(AppStates.Exit);
    }

    public void Dispose() {
        _mainMenuUI.StartButtonClicked -= OnStartButtonClicked;
        _mainMenuUI.ExitButtonClicked -= OnExitButtonClicked;
    }
}
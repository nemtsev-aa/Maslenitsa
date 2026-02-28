using UnityEngine;
using Zenject;

public sealed class ApplicationController : MonoBehaviour {
    [SerializeField] private MainMenuController _mainMenuController;
    [SerializeField] private GameplayController _gameplayController;

    private AppStates _currentState = AppStates.MainMenu;

    public void SetApplicationState(AppStates state) {

        if (state == _currentState) 
            return;

        _currentState = state;

        if (_currentState == AppStates.Exit) 
            Exit();
        
        if (_currentState == AppStates.Init) {
            _mainMenuController.Init(this);
            _gameplayController.Init(this);
            return;
        }

        if (_currentState == AppStates.Gameplay) {
            _mainMenuController.ChangeState(false);
            _gameplayController.ChangeState(true);
            return;
        }

        if (_currentState == AppStates.MainMenu) {
            _mainMenuController.ChangeState(true);
            _gameplayController.ChangeState(false);
            return;
        }
    }

    private void Exit() {
        _mainMenuController.ChangeState(false);
        _gameplayController.ChangeState(false);

        Application.Quit();
    }

    public enum AppStates {
        Init = 0,
        MainMenu = 1,
        Gameplay = 2,
        Pause = 3,
        Exit = 4
    }
}


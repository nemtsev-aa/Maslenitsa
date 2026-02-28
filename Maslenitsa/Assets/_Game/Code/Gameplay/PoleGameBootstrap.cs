using UnityEngine;

public class PoleGameBootstrap : MonoBehaviour {
    [SerializeField] private ApplicationController _applicationController;

    private void Awake() {
        _applicationController.SetApplicationState(ApplicationController.AppStates.Init);
    }

    private void Start() {    
        _applicationController.SetApplicationState(ApplicationController.AppStates.MainMenu);
    }
}
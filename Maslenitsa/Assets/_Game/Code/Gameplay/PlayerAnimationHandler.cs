using UnityEngine;
using System;

[Serializable]
public sealed class PlayerAnimatorHandler {
    private const string CLIMB_KEY = "IsClimb";

    private Animator _animator;

    public PlayerAnimatorHandler(Animator animator) {
        _animator = animator;   
    }

    public void SetClimpState(bool state) {
        _animator.SetBool(CLIMB_KEY, state);
    }
}

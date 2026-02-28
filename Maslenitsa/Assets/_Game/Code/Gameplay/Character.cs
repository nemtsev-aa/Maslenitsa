using UnityEngine;

public sealed class Character : MonoBehaviour {
    public PlayerAnimatorHandler AnimatorHandler { get; private set;  }

    [SerializeField] private Animator _animator;

    public void Init() {
        AnimatorHandler = new PlayerAnimatorHandler(_animator);
    }
}

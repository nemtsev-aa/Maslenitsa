using System;

public interface IPoleInputService {
    event Action OnClimbStart;
    event Action OnClimbEnd;
    bool IsClimbing { get; }
    void Enable();
    void Disable();
}

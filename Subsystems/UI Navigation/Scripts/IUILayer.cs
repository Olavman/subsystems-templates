using Godot;
using System;

public interface IUILayer
{
    void OnEnter();
    void OnExit();
    void HandleNavigation(NavigationCommand command);
}

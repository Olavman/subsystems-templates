using Godot;
using System;

public partial class MainMenu : Control, IUILayer
{
    private UINavigationController _nav = new();
    public override void _Ready()
    {
        _nav.Register(GetNode<Focusa)
    }
    public void HandleNavigation(NavigationCommand command)
    {
        throw new NotImplementedException();
    }

    public void OnEnter()
    {
        throw new NotImplementedException();
    }

    public void OnExit()
    {
        throw new NotImplementedException();
    }
}

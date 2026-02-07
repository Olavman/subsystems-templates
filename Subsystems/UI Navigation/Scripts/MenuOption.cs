using Godot;
using System;

public abstract class MenuOption : Control, IFocusable
{

    void IFocusable.Focus()
    {
		Modulate = Colors.Yellow;
    }

    void IFocusable.Unfocus()
    {
		Modulate = Colors.White;
    }

    void IFocusable.Activate()
    {
		GD.Print(this + " activated");
    }

	public Vector2 GetCenterGlobalPosition()
	{
		return GlobalPosition + Size /2;
	}
}

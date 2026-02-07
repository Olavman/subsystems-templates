using Godot;
using System;

public interface IFocusable
{
	public void Focus();
	public void Unfocus();
	public void Activate();
	public Vector2 GetCenterGlobalPosition();
}

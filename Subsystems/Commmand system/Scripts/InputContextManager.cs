using Godot;
using System;

public enum InputContext
{
    Gameplay,
    UI
}

public static class InputContextManager
{
	// Current active context
	public static InputContext CurrentContext{get; private set;} = InputContext.Gameplay;

	public static void SetContext(InputContext context)
	{
		CurrentContext = context;
	}
}

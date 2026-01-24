using Godot;
using System;
using System.Collections.Generic;

public enum InputAction
{
	Jump,
	Confirm,
	Cancel,
	MoveUp,
	MoveDown
}

public partial class InputBindings
{
	private readonly Dictionary<Key, InputAction> _bindings =new();

	//
	public void Bind(Key key, InputAction action)
	{
		_bindings[key] = action;
	}

	public bool TryGetAction(Key key, out InputAction action)
	{
		return _bindings.TryGetValue(key, out action);
	}
}

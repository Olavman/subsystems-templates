using Godot;
using System;
using System.Collections.Generic;

public class UIManager : Node
{
	private Stack<IUILayer> _stack = new();
	
	public override void _Ready()
	{
		EventBus.Subscribe<NavigationCommand>(OnNavigationCommand);
	}

	private void OnNavigationCommand(NavigationCommand command)
	{
		if (_stack.Count == 0)
			return;
		
		_stack.Peek().HandleNavigation(command);
	}

	public void Push (IUILayer layer)
	{
		if (_stack.Count > 0)
			_stack.Peek().OnExit();
		
		_stack.Push(layer);
		layer.OnEnter();
	}

	public void Pop()
	{
		if (_stack.Count == 0)
			return;
		
		_stack.Pop().OnExit();

		if(_stack.Count > 0)
			_stack.Peek().OnEnter();
	}

	// public void Handle (NavigationCommand command)
	// {
	// 	if (_stack.Count == 0)
	// 		return;
		
	// 	_stack.Peek().HandleNavigation(command);
	// }
}

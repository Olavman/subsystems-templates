using Godot;
using System;
using System.Collections.Generic;

public enum NavigationCommand
{
	Up,
	Down,
	Left,
	Right,
	Confirm,
	Cancel
}

public class UINavigationController
{
	private List<IFocusable> _elements = new();
	private IFocusable _current;

	// Register new UI elements like buttons
	public void Register (IFocusable element)
	{
		_elements.Add(element);

		// The first element to be registered will be focused
		if (_current == null)
		{
			_current = element;
			_current.Focus();
		}
	}

	// Clear all the elements
	public void Clear()
	{
		_elements.Clear();
		_current = null;
	}

	//
	public void Handle(NavigationCommand command)
	{
		if (_current == null)
			return;
		
		// UI element is clicked
		if (command == NavigationCommand.Confirm)
		{
			_current.Activate();
			return;
		}

		//
		var next = FindNext(command);
		if (next == null)
			return;
		

		_current.Unfocus();
		_current = next;
		_current.Focus();
	}

	// Find direction from one UI element to the next dynamically
	private IFocusable FindNext(NavigationCommand command)
	{
		Vector2 currentPos = _current.GetCenterGlobalPosition();

		IFocusable best = null;
		float bestScore = float.MaxValue;

		foreach (var e in _elements)
		{
			if (e == _current) 
				continue;
			
			Vector2 dir = e.GetCenterGlobalPosition() - currentPos;

			if (!IsInDirection(dir, command)) 
				continue;
			
			float score = dir.Length();
			if (score < bestScore)
			{
				bestScore = score;
				best = e;
			}
		}

		return best;
	}

	private bool IsInDirection(Vector2 dir, NavigationCommand command)
	{
		return command switch
		{
			NavigationCommand.Up => dir.Y < 0,
			NavigationCommand.Down => dir.Y > 0,
			NavigationCommand.Left => dir.X < 0,
			NavigationCommand.Right => dir.X > 0,
			_ => false
		};
	}
}

using Godot;
using System;

public class StateMachine
{
	private IState _currentState;
	public IState CurrentState => _currentState;
	public Type CurrentStateType => _currentState.GetType();

	// Change to a new state
	public void ChangeState(IState nextState)
	{
		if (_currentState == nextState) return;

		_currentState?.Exit();
		_currentState = nextState;
		_currentState.Enter();
	}

	// Called every frame for non-physics related updates
	public void LogicUpdate(double delta)
	{
		_currentState?.LogicUpdate(delta);
	}

	// Called every physics frame for physics related updates
	public void PhysicsUpdate(double delta)
	{
		_currentState?.PhysicsUpdate(delta);
	}

	// Called to handle input events
	public void HandleInput(InputEvent e)
	{
		_currentState?.HandleInput(e);
	}
}

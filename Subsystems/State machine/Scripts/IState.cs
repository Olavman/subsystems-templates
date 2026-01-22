using Godot;
using System;

public interface IState 
{
	// Called when the state is entered
	void Enter();

	// Called when the state is exited
	void Exit();

	// Called every frame for non-physics related updates
	void LogicUpdate(double delta);

	// Called every physics frame for physics related updates
	void PhysicsUpdate(double delta);
	
	// Called to handle input events
	void HandleInput(InputEvent e);
}

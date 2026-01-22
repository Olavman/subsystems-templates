using Godot;
using System;

public partial class Entity : Node2D // Node2D is used for 2D entities. It can be changed to another type as needed.
{
	// Toggle to show or hide debug information
	[Export] public bool IsDebugMode { get; set; } = true;
	
	// The finite state machine instance
	public StateMachine FSM {get; private set; } = new StateMachine();

	// Label to display the current state name
	public Label StateName {get; private set;}


	// Predefined states for easy access. This is customizable based on your needs.
	public IdleState Idle { get; private set; }
	public AlertState Alert { get; private set; }
	public AttackState Attack { get; private set; }
	

	public override void _Ready()
	{
		// Cache the label node and set its visibility based on debug mode
		StateName = GetNode<Label>("StateName");
		StateName.Visible = IsDebugMode;

		// Initialize predefined states
		Idle = new IdleState(this);
		Alert = new AlertState(this);
		Attack = new AttackState(this);

		// Start in the Idle State
		FSM.ChangeState(Idle);
	}

	public override void _Process(double delta)
	{
		FSM.LogicUpdate(delta);
	}

	public override void _PhysicsProcess(double delta)
	{
		FSM.PhysicsUpdate(delta);
	}

	public override void _Input(InputEvent e)
	{
		FSM.HandleInput(e);

		// Demonstrates that you can fetch the current state
		// GD.Print(FSM.CurrentState);
		// GD.Print(FSM.CurrentStateType);
	}
}

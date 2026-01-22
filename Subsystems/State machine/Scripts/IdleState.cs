using Godot;

public sealed class IdleState : BaseState
{

	public IdleState(Entity entity) : base(entity) {}

	public override void Enter()
	{
        _entity.StateName.Text = "Idle State";
        _entity.Modulate = Colors.White;
	}

	public override void Exit()
	{
	}

	public override void LogicUpdate(double delta)
	{
        Vector2 mousePosition = _entity.GetViewport().GetMousePosition();

        if (mousePosition.DistanceTo(_entity.GlobalPosition) < 100)
        {
            _entity.FSM.ChangeState(new AlertState(_entity));
        }
	}

	public override void PhysicsUpdate(double delta)
	{
	}

	public override void HandleInput(InputEvent e)
	{
        if (e is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
        {
            _entity.FSM.ChangeState(_entity.Attack);
        }
	}
}
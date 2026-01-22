using Godot;

public sealed class AlertState : BaseState
{
    private double _timeInState;
    private const double ATTACK_DELAY = 2.0;

	public AlertState(Entity entity) : base(entity) {}

    public override void Enter()
    {
        _entity.StateName.Text = "Alert State";
        _timeInState = 0.0;
        _entity.Modulate = Colors.Red;
    }

    public override void Exit()
    {
    }

    public override void HandleInput(InputEvent e)
    {
    }

    public override void LogicUpdate(double delta)
    {
        _timeInState += delta;

        Vector2 mousePosition = _entity.GetViewport().GetMousePosition();
        double distance = mousePosition.DistanceTo(_entity.GlobalPosition);

        if (distance > 300)
        {
            _entity.FSM.ChangeState(new IdleState(_entity));
        }

        if (_timeInState > ATTACK_DELAY)
        {
            _entity.FSM.ChangeState(new AttackState(_entity));
        }
    }

    public override void PhysicsUpdate(double delta)
    {

    }
}
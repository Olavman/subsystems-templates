using Godot;

public sealed class AttackState : BaseState
{

    private double _timeWithoutVision;
    private const double LOST_VISION_TIME = 1.0;
    private const float SCALE_MULTIPLIER = 1.2f;
	public AttackState(Entity entity) : base(entity) {}

    public override void Enter()
    {
        _entity.StateName.Text = "Attack State";
        _entity.Modulate = Colors.Red;
        _timeWithoutVision = 0;
        _entity.Scale *= SCALE_MULTIPLIER;
    }

    public override void Exit()
    {
        _entity.Scale /= SCALE_MULTIPLIER;
    }

    public override void HandleInput(InputEvent e)
    {
    }

    public override void LogicUpdate(double delta)
    {
    }

    public override void PhysicsUpdate(double delta)
    {
        Vector2 mousePosition = _entity.GetViewport().GetMousePosition();

        _entity.GlobalPosition = _entity.GlobalPosition.MoveToward(mousePosition, (float)delta *200);        
        _entity.LookAt(mousePosition);

        double distance = _entity.GlobalPosition.DistanceTo(mousePosition);
        if (distance > 300)
        {
            _timeWithoutVision += delta;
            if (_timeWithoutVision > LOST_VISION_TIME)
            {
                _entity.FSM.ChangeState(new IdleState(_entity));
            }
        }
        else
        {
            _timeWithoutVision = 0;
        }
    }
}
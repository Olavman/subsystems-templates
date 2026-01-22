using Godot;
using System;

public partial class BaseState : IState
{
	protected readonly Entity _entity;
	protected BaseState(Entity entity) => _entity = entity;

    public virtual void Enter() {}

    public virtual void Exit() {}

    public virtual void LogicUpdate(double delta) {}
    public virtual void PhysicsUpdate(double delta) {}

    public virtual void HandleInput(InputEvent e) {}
}

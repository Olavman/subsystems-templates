using Godot;
using System;
using System.Collections.Generic;


public partial class InputMapper : Node
{
    public InputContext CurrentContext {get; set;}

    // Maps keys to abstract actions
    private readonly InputBindings _bindings =new();
    
    // Which actions are allowed per context
    private readonly Dictionary<InputContext, HashSet<InputAction>> _allowedActions = new();

    public override void _Ready()
    {
        // Default bindings
        _bindings.Bind(Key.Space, InputAction.Jump);
        _bindings.Bind(Key.Enter, InputAction.Confirm);
        _bindings.Bind(Key.Escape, InputAction.Cancel);

        // Gameplay allowed actions
        _allowedActions[InputContext.Gameplay] = new()
        {
            InputAction.Jump
        };

        // UI allowed actions
        _allowedActions[InputContext.UI] = new()
        {
            InputAction.Confirm,
            InputAction.Cancel
        };
    }

    public override void _Input(InputEvent e)
    {
        if (e is not InputEventKey key || !key.Pressed)
            return;

        // I key is not bound, ignore
        if (!_bindings.TryGetAction(key.Keycode, out var action))
            return;

        // If action is not allowed in current context, ignore
        if (!_allowedActions[InputContextManager.CurrentContext].Contains(action) )
            return;

        //Convert action to command
        ICommand command = ActionToCommand(action);

        if (command != null)
            EventBus.Publish(command);
    }

    private ICommand ActionToCommand(InputAction action)
    {
        return action switch
        {
            InputAction.Jump => new JumpCommand(),
            InputAction.Confirm => new ConfirmCommand(),
            InputAction.Cancel => new CancelCommand(),
            _=> null
        };
    }
}

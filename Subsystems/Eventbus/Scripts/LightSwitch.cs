using Godot;
using System;

public partial class LightSwitch : TextureRect
{
	private bool _on = true;

    public override void _Ready()
    {
		EventBus.Publish(new LightswitchClickedEvent(_on));
    }

    public override void _GuiInput(InputEvent e)
    {
		if (e is InputEventMouseButton mouseEvent && mouseEvent.Pressed)
		{
			_on = !_on;
			EventBus.Publish(new LightswitchClickedEvent(_on));
		}
    }
}

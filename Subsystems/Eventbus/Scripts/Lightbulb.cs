using Godot;
using System;

public partial class Lightbulb : PointLight2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		EventBus.Subscribe<LightswitchClickedEvent>(OnLightswitchClicked);
		EventBus.Publish(new LightswitchClickedEvent(true)); // Turn itself on at start
	}

	private void OnLightswitchClicked(LightswitchClickedEvent e)
	{
		if (e.On)
		{
			Energy = 2.5f;
		}
		else 
		{
			Energy = 1;
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		EventBus.Unsubscribe<LightswitchClickedEvent>(OnLightswitchClicked);
	}
}

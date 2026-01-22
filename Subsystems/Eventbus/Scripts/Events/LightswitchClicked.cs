using Godot;
using System;

public partial class LightswitchClickedEvent : IEvent
{
	public readonly bool On;

	public LightswitchClickedEvent(bool on)
	{
		On = on;
	}
}

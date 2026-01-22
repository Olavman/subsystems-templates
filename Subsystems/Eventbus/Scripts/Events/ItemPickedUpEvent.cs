using Godot;
using System;
using System.Collections.Generic;
public struct ItemPickedUpEvent : IEvent
{
	public readonly IItem Item;
	public readonly int Amount;

	public ItemPickedUpEvent(IItem item, int amount)
	{
		Item = item;
		Amount = amount;
	}
}

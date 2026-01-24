using Godot;
using System;
using System.Collections.Generic;

public static class EventBus
{
	// Map event type -> list of listeners
	private static readonly Dictionary<Type, List<Delegate>> _listeners = new();

	// Subcribe to an event type
	public static void Subscribe <T>(Action<T> callback) //where T : IEvent
	{
		var type = typeof(T);

		if (!_listeners.TryGetValue(type, out var callbacks))
		{
			callbacks = new List<Delegate>();
			_listeners[type] = callbacks;
		}

		// Prevent double subscription
		if (!callbacks.Contains(callback))
		{
			callbacks.Add(callback);
		}
	}

	// Unsubscribe from an event type
	// Nodes should unsibscribe in _ExitTree() to prevent ghost listeners
	public static void Unsubscribe <T>(Action<T> callback) //where T : IEvent
	{
		var type = typeof (T);

		if (!_listeners.TryGetValue(type, out var callbacks))
		{
			return;
		}

		callbacks.Remove(callback);

		// Cleanup empty lists
		if (callbacks.Count == 0)
		{
			_listeners.Remove(type);
		}
	}

	// Publish an event
	public static void Publish<T>(T message) //where T : IEvent
	{
		var type = typeof(T);

		if (!_listeners.TryGetValue(type, out var callbacks))
		{
			return;
		}

		// Copy to avoid modification during iteration
		var snapshot = callbacks.ToArray();

		foreach (var callback in snapshot)
		{
			((Action<T>)callback).Invoke(message);
		}
	}

	// Clear everything (useful for scene reloads / tests)
	public static void Clear()
	{
		_listeners.Clear();
	}
}

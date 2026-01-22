using Godot;
using System;
using System.Collections.Generic;

public partial class Game : Node
{
	[Export] public PackedScene[] SceneArray {get;set;}
	public int CurrentScene = 0;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PreviousScene();
	}

	public override void _Input (InputEvent e)
	{
		if (Input.IsActionJustPressed("next_scene")) NextScene();
		if (Input.IsActionJustPressed("previous_scene")) PreviousScene();
	}

	public void ClearTree()
	{
		for (int i = GetChildCount(); i > 0; i--)
		{
			Node child = GetChild(i-1);
			child.QueueFree();
		}
	}

	public void PreviousScene()
	{
		GD.Print("Previous scene");
		ClearTree();
		CurrentScene = Math.Max(CurrentScene-1, 0);
		var scene = SceneArray[CurrentScene];
		Node instance = scene.Instantiate();
		AddChild(instance);
	}

	public void NextScene()
	{
		GD.Print("Next scene");
		ClearTree();
		CurrentScene = Math.Min(CurrentScene+1, SceneArray.Length - 1);
		var scene = SceneArray[CurrentScene];
		Node instance = scene.Instantiate();
		AddChild(instance);
	}
}

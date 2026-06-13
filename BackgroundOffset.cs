using Godot;
using System;
using System.Diagnostics;

public partial class BackgroundOffset : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Vector2 Loc = GetViewport().GetVisibleRect().Size/2;
		if(Position != Loc) Position = Loc;
	}
}

using Godot;
using System;
using System.Diagnostics;

public partial class CameraMotion : Camera2D
{

	bool Scroll;
	float ZoomRate;
	float MaxZoom;
	float MinZoom;
	float LineZoom;
	Node2D Lines;
	Parallax2D Parallax;

	Vector2 SavedMousePos;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Scroll = false;
		ZoomRate = 0.1F;
		MaxZoom = 3.0F;
		MinZoom = 0.5F;
		LineZoom = 1.0F;
		Lines = GetNode<Node2D>("..//BackgroundOffset//Parallax2D//Lines");
		Parallax = GetNode<Parallax2D>("..//BackgroundOffset//Parallax2D");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Zoom.X >= LineZoom) Lines.Visible = true;
		else Lines.Visible = false;

		Parallax.RepeatTimes = (int)MathF.Ceiling(MathF.Max(GetViewportRect().Size.X, GetViewportRect().Size.Y) / Zoom.X / 1024);
	}

    public override void _Input(InputEvent @event)
    {
        if(@event.IsActionPressed("Scroll_Camera"))
		{
			SavedMousePos = GetViewport().GetMousePosition();
			Input.MouseMode = Input.MouseModeEnum.Captured;
			Scroll = true;
		}
        else if(@event.IsActionReleased("Scroll_Camera"))
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
			Input.WarpMouse(SavedMousePos);
			Scroll = false;
		}else if(@event.IsActionPressed("Zoom_In"))
		{
			float zoomAmount = MathF.Min(Zoom.X + ZoomRate, MaxZoom);
			Zoom = new Vector2(zoomAmount, zoomAmount);
		}else if(@event.IsActionPressed("Zoom_Out"))
		{
			float zoomAmount = MathF.Max(Zoom.X - ZoomRate, MinZoom);
			Zoom = new Vector2(zoomAmount, zoomAmount);
		}



		if(@event is InputEventMouseMotion && Scroll)
		{
			SavedMousePos += ((InputEventMouseMotion)@event).Relative;
			Position -= ((InputEventMouseMotion)@event).Relative;
		}
    }

}

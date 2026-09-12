using Godot;
using System;

public partial class TileRender : Node2D
{
	public override void _Ready()
	{
		
	}
	public override void _Draw()
	{
		DrawRect(new Rect2(0f,0f,32f,32f), new Color(0f,0f,0f,0.5f));
	}
}

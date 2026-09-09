using Godot;
using System;

public partial class GridRender : Node2D
{
	private Font font;
	public override void _Ready()
	{
		font = GD.Load<Font>("res://assets/jbmono.ttf");
	}
	public override void _Draw()
	{
		DrawLine(Vector2.Zero, new Vector2(100f, 0f), Colors.White, 10f);
		DrawLine(Vector2.Zero, new Vector2(-100f, 0f), Colors.White, 10f);
		DrawLine(Vector2.Zero, new Vector2(0f, -100f), Colors.White, 10f);
		DrawLine(Vector2.Zero, new Vector2(0f,100f), Colors.White, 10f);

		DrawString(font, new Vector2(-62, 20), "(0, 0)", HorizontalAlignment.Right, -1f, 16, Colors.White);
	}
}

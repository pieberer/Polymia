using Godot;
using System;

public partial class GridRender : Node2D
{
	private Font font;
	public override void _Ready()
	{
		font = GD.Load<Font>("res://assets/jbmono.ttf");
	}

	[Export] private float LineThickness = 4f;
	[Export] private Color LineColor = new Color(255f,255f,255f,1f);

	public override void _Draw()
	{
		DrawChunk(0,0);

		DrawString(font, new Vector2(-62, 20), "(0, 0)", HorizontalAlignment.Right, -1f, 16, Colors.White);
	}

	private void DrawChunk(int direction, int order) {
		DrawLine(Vector2.Zero, new Vector2(128f, 0f), LineColor, LineThickness);
		DrawLine(new Vector2(0f,64f), new Vector2(128f, 64f), LineColor, LineThickness);

		DrawLine(Vector2.Zero, new Vector2(0f,128f), LineColor, LineThickness);
		DrawLine(new Vector2(64f,0f), new Vector2(64f,128f), LineColor, LineThickness);

	}
}

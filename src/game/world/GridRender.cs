using Godot;
using System;

public partial class GridRender : Node2D
{
	private Font font;
	public override void _Ready()
	{
		font = GD.Load<Font>("res://assets/jbmono.ttf");
	}

	[Export] private float LineThickness = 1f;
	[Export] private Color LineColor = new Color(255f,255f,255f,0.5f);

	[Export] private int GridWidth = 16;
	[Export] private int CellWidth = 32;

	public override void _Draw()
	{
		DrawChunk(new Vector2(1,1),0);
		DrawChunk(new Vector2(1,-1),0);
		DrawChunk(new Vector2(-1,-1),0);
		DrawChunk(new Vector2(-1,1),0);

		DrawString(font, new Vector2(-56, 16), "(0, 0)", HorizontalAlignment.Right, -1f, 16, LineColor);
	}

	private void DrawChunk(Vector2 direction, int order) {
		float x;
		float y;

		for (int i = 0; i <= GridWidth; i++) { // this is the hotizontla liens
			y = i * CellWidth;
			DrawLine(new Vector2(0f, y * direction.Y),
					new Vector2(CellWidth * GridWidth * direction.X, y * direction.Y),
					LineColor, LineThickness);
		}

		for (int i = 0; i <= GridWidth; i++) { // ts is the vetical line
			x = i * CellWidth;
			DrawLine(new Vector2(x * direction.X, 0f),
					new Vector2(x * direction.X, CellWidth * GridWidth * direction.Y),
					LineColor, LineThickness);
		}
	}
}

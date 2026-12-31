using Godot;
using System;

public partial class TileRender : Node2D
{
	public static int CellWidth = 32; // px
	public static Chunk Data { get; private set; } = new();
	public override void _Draw()
	{
		for (int y = 0; y < Chunk.Size; y++)
			for (int x = 0; x <Chunk.Size; x++)
				DrawRect(new Rect2(x * CellWidth, y * CellWidth, CellWidth, CellWidth),
					Data.Get(new Vector2(x,y)) ? Colors.Green : Colors.Red);
	}

	public void Redraw() => QueueRedraw();
}

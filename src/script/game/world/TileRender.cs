using Godot;
using System;

public partial class TileRender : Node2D
{
	[Export] private int CellWidth = 32; // px
	public Chunk Data { get; private set; } = new();
	public override void _Ready() => Data.Set(new Vector2(1, 2), true);
	public override void _Draw()
	{
		for (int y = 0; y < Chunk.Size; y++)
			for (int x = 0; x <Chunk.Size; x++)
				DrawRect(new Rect2(x * CellWidth, y * CellWidth, CellWidth, CellWidth),
					Data.Get(new Vector2(x,y)) ? Colors.Green : Colors.Red);
	}
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton && mouseButton.Pressed)
		{
			if(Input.IsActionJustPressed("m1"))
			{
				Vector2 location = GetGlobalMousePosition();

				if (location.X < 0 || location.Y < 0 || location.X > Chunk.Size * CellWidth || location.Y > Chunk.Size * CellWidth)
					return;

				bool cellState = Data.Get(location / CellWidth);

				Data.Set(location / CellWidth, cellState ? false : true);
				Redraw();

				GD.Print(location, cellState);
			}
		}
	}

	public void Redraw() => QueueRedraw();
}

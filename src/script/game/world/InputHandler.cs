using Godot;
using System;

public partial class InputHandler : Node2D
{
	private static int cw = TileRender.CellWidth;
	private static Chunk Data = TileRender.Data;
	private TileRender _render;
	public void HookUp(TileRender renderer) => _render = renderer;

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButton && mouseButton.Pressed)
		{
			if(Input.IsActionJustPressed("m1"))
			{
				Vector2 location = GetGlobalMousePosition();

				if (location.X < 0 || location.Y < 0 || location.X > Chunk.Size * cw || location.Y > Chunk.Size * cw)
					return;

				bool cellState = Data.Get(location / cw);

				Data.Set(location / cw, cellState ? false : true);
				_render.Redraw();

				GD.Print(location, cellState);
			}
		}
	}
}

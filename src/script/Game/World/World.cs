using Godot;
using System;

public partial class World : Node2D
{
	private TileRender _tileRender;
	private InputHandler _inputHandler;
	public override void _Ready()
	{
		_tileRender = GetNode<TileRender>("TileRender");
		_inputHandler = GetNode<InputHandler>("InputHandler");

		_inputHandler.HookUp(_tileRender);
	}
	public override void _Process(double delta)
	{
	}
}

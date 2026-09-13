using Godot;

public partial class ScreenView : Camera2D
{
	private Vector2 _zoom = Vector2.One;
	[Export] private float ZoomSpeed = 0.1f;
	private Vector2 _input;
	private Vector2 _centerPos = Vector2.Zero;
	private float _speed;
	[Export] private float BaseSpeed = 800f;
	[Export] private float Interpolation = 20f;
	public override void _Process(double delta)
	{
		_speed = BaseSpeed;
		if (Input.IsActionPressed("lshift")) _speed *= 2;
		_input = Input.GetVector("key_a","key_d","key_w","key_s");
		_centerPos += _input * _speed * (float)delta / Zoom;
		
		Position = Position.Lerp(_centerPos, Interpolation * (float)delta);
		Zoom = Zoom.Lerp(_zoom, Interpolation * (float)delta);
	}
	private Vector2 dist = Vector2.Zero;
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion)
		{
			if (Input.IsActionPressed("m3"))
			{
				_centerPos -= motion.Relative / Zoom;
			}
		}
		if (@event is InputEventMouseButton mouseButton && mouseButton.Pressed)
		{
			dist = GetGlobalMousePosition() - Position;
			if (Input.IsActionJustPressed("scroll_up") && _zoom.X < 2 && _zoom.Y < 2)
			{
				_zoom += new Vector2(ZoomSpeed,ZoomSpeed);
				_centerPos += ZoomSpeed * dist / _zoom;
			}
			else if (Input.IsActionJustPressed("scroll_down") && _zoom.X > 0.5 && _zoom.Y > 0.5)
			{
				_zoom -= new Vector2(ZoomSpeed,ZoomSpeed);
			}
		}
	}
}

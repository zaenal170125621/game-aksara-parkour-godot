using Godot;

public partial class parallax : ParallaxBackground
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		ScrollOffset = new Vector2(
			ScrollOffset.X - (40 * (float)delta),
			ScrollOffset.Y
		);
	}
}

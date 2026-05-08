using Godot;

public partial class guide : Control
{
	public override void _Ready()
	{
		// Kosongkan atau tambahkan logika jika diperlukan
	}

	private void _on_BtnBack_pressed()
	{
		Error error = GetTree().ChangeSceneToFile("res://scenes/Welcome.tscn");
		if (error != Error.Ok)
		{
			GD.Print("Scene Tidak Ada");
		}
	}
}

using Godot;

public partial class welcome : Control
{
	public override void _Ready()
	{
		GD.Print("Script Loaded!");
	}

	private void _on_BtnKarya1_pressed()
	{
		GD.Print("BtnKarya1 ditekan!");
		Error error = GetTree().ChangeSceneToFile("res://scenes/world.tscn");
		if (error != Error.Ok)
		{
			GD.Print("Scene Karya1 tidak ditemukan!");
		}
	}

	private void _on_BtnAbout_pressed()
	{
		GD.Print("BtnAbout ditekan!");
		Error error = GetTree().ChangeSceneToFile("res://scenes/About.tscn");
		if (error != Error.Ok)
		{
			GD.Print("Scene About tidak ditemukan!");
		}
	}

	private void _on_BtnGuide_pressed()
	{
		GD.Print("BtnGuide ditekan!");
		Error error = GetTree().ChangeSceneToFile("res://scenes/Guide.tscn");
		if (error != Error.Ok)
		{
			GD.Print("Scene Guide tidak ditemukan!");
		}
	}

	private void _on_BtnExit_pressed()
	{
		GD.Print("BtnExit ditekan! Keluar dari game.");
		GetTree().Quit();
	}
}

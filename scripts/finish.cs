using Godot;
using System;

public partial class finish : Node3D
{
	[Export] private Area3D finishArea;
	[Export] private Label finishLabel;
	[Export] private Button backButton;

	private bool _alreadyGoingBack = false;

	public override void _Ready()
	{
		finishLabel.Visible = false;
		backButton.Visible = false;

		// Pastikan node tidak null
		if (finishArea != null)
			finishArea.BodyEntered += _on_finish_body_entered;

		if (backButton != null)
			backButton.Pressed += OnBackButtonPressed;
		else
			GD.PrintErr("Back button not assigned!");
	}

	private void _on_finish_body_entered(Node3D body)
	{
		if (body is CharacterBody3D)
		{
			finishLabel.Visible = true;
			backButton.Visible = true;

			// Pause the game
			GetTree().Paused = true;

			// Show mouse cursor
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
	}

	private void OnBackButtonPressed()
	{
		if (_alreadyGoingBack)
			return;

		_alreadyGoingBack = true;

		if (!IsInsideTree())
		{
			GD.PrintErr("Node is not inside the scene tree anymore!");
			return;
		}

		GD.Print("Returning to Main Menu...");

		// Unpause and reset mouse
		GetTree().Paused = false;

		// Load the welcome scene
		GetTree().ChangeSceneToFile("res://scenes/world.tscn");
	}
}

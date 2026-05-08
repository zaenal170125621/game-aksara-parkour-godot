using Godot;
using System;

public partial class start : Node3D
{
	[Export] private Area3D startArea;
	[Export] private Label startLabel;
	[Export] private LineEdit nameInput;

	private bool playerInArea = false;

	public override void _Ready()
	{
		startLabel.Visible = false;
		nameInput.Visible = false;

		if (startArea != null)
		{
			startArea.BodyEntered += OnStartAreaEntered;
			startArea.BodyExited += OnStartAreaExited;
		}
		else
		{
			GD.PrintErr("StartArea belum di-assign!");
		}
	}

	public override void _Process(double delta)
	{
		if (playerInArea && Input.IsActionJustPressed("ui_accept"))
		{
			string playerName = nameInput.Text.Trim();

			if (string.IsNullOrEmpty(playerName))
			{
				startLabel.Text = "Masukkan nama terlebih dahulu!";
				return;
			}

			Global.PlayerName = playerName;
			GD.Print("Nama disimpan: " + Global.PlayerName);

			GetTree().Paused = false;
			Input.MouseMode = Input.MouseModeEnum.Captured;
			GetTree().ChangeSceneToFile("res://scenes/level1.tscn");
		}
	}

	private void OnStartAreaEntered(Node3D body)
	{
		if (body is CharacterBody3D)
		{
			playerInArea = true;
			startLabel.Visible = true;
			startLabel.Text = "Masukkan nama dan tekan [Enter]";
			nameInput.Visible = true;
			nameInput.GrabFocus();
		}
	}

	private void OnStartAreaExited(Node3D body)
	{
		if (body is CharacterBody3D)
		{
			playerInArea = false;
			startLabel.Visible = false;
			nameInput.Visible = false;
		}
	}
}

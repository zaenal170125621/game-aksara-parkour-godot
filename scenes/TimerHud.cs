using Godot;
using System;

public partial class TimerHud : CanvasLayer
{
	private Label timerLabel;
	private Label nameLabel;
	private float elapsedTime = 0f;

	public override void _Ready()
	{
		timerLabel = GetNode<Label>("TimerLabel");
		nameLabel = GetNode<Label>("PlayerNameLabel");

		timerLabel.Text = "00:00:00";
		nameLabel.Text = $"Pemain: {Global.PlayerName}";

		GD.Print("Nama di HUD: " + Global.PlayerName);
	}

	public override void _Process(double delta)
	{
		elapsedTime += (float)delta;

		int totalSeconds = (int)elapsedTime;
		int hours = totalSeconds / 3600;
		int minutes = (totalSeconds % 3600) / 60;
		int seconds = totalSeconds % 60;

		timerLabel.Text = $"{hours:D2}:{minutes:D2}:{seconds:D2}";
	}
}

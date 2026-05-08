using Godot;
using System;

public partial class pause : Node
{
	private Panel pausePanel;
	private Button resumeButton;
	private bool isPaused = false;

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		SetupPauseUI();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel"))
		{
			TogglePause();
		}
	}

	private void TogglePause()
	{
		isPaused = !isPaused;
		GetTree().Paused = isPaused;
		pausePanel.Visible = isPaused;

		Input.MouseMode = isPaused
			? Input.MouseModeEnum.Visible
			: Input.MouseModeEnum.Captured;
	}

	private void SetupPauseUI()
	{
		pausePanel = new Panel
		{
			Position = new Vector2(350, 100),
			Size = new Vector2(700, 420),
			Visible = false,
			ProcessMode = ProcessModeEnum.Always
		};
		AddChild(pausePanel);

		Label controlLabel = new Label
		{
			Text = "Kontrol Pemain:\n\n" +
				   "W / A / S / D - Gerak\n" +
				   "Space - Lompat (Double Jump)\n" +
				   "Shift - Roll\n" +
				   "U / klik kiri - Dorong Objek (pushable)\n" +
				   "Shift - Roll\n" +
					"Trackpad/Mouse - rotate camera\n" +
				   "ESC - Pause",
			Position = new Vector2(20, 20),
			Size = new Vector2(640, 320),
			AutowrapMode = TextServer.AutowrapMode.WordSmart
		};
		pausePanel.AddChild(controlLabel);

		resumeButton = new Button
		{
			Text = "Resume",
			Position = new Vector2(250, 340),
			Size = new Vector2(200, 40),
			ProcessMode = ProcessModeEnum.Always
		};
		resumeButton.Pressed += TogglePause;
		pausePanel.AddChild(resumeButton);
	}
}

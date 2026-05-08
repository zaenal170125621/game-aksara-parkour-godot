using Godot;
using System;

public partial class coin : Area3D
{
	private float time = 0.0f;
	private bool grabbed = false;
	private MeshInstance3D mesh;
	private GpuParticles3D particles;
	private AudioStreamPlayer3D audio;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;

		mesh = GetNodeOrNull<MeshInstance3D>("Mesh");
		particles = GetNodeOrNull<GpuParticles3D>("Particles");
		audio = GetNodeOrNull<AudioStreamPlayer3D>("AudioStreamPlayer3D");

		if (audio != null)
		{
			if (audio.Stream == null)
			{
				var coinSound = GD.Load<AudioStream>("res://sounds/coin.ogg");
				if (coinSound != null)
					audio.Stream = coinSound;
				else
					GD.PushWarning("coin.ogg not found in res://sounds/");
			}
		}
		else
		{
			GD.PushWarning("AudioStreamPlayer3D node not found on Coin.");
		}
	}

	public override void _Process(double delta)
	{
		RotateY(2.0f * (float)delta);
		Vector3 pos = Position;
		pos.Y += (float)(Mathf.Cos(time * 5.0f) * 1.0f) * (float)delta;
		Position = pos;
		time += (float)delta;
	}

	private void OnBodyEntered(Node body)
	{
		if (body.HasMethod("CollectCoin") && !grabbed)
		{
			body.Call("CollectCoin");

			if (audio != null && audio.Stream != null)
			{
				audio.Play();
			}
			else
			{
				GD.PushWarning("Coin audio is not set up properly. Check AudioStreamPlayer3D node and its Stream.");
			}

			if (mesh != null)
				mesh.QueueFree();

			if (particles != null)
				particles.Emitting = false;

			grabbed = true;

			if (audio != null && audio.Stream != null)
			{
				var timer = GetTree().CreateTimer(audio.Stream.GetLength());
				timer.Timeout += QueueFree;
			}
			else
			{
				QueueFree();
			}
		}
	}
}

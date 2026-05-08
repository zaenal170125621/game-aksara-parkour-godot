using Godot;
using System;

public partial class MovingPlatform : AnimatableBody3D
{
	[Export] public Vector3 MoveOffset = new Vector3(4, 0, 0);
	[Export] public float MoveDuration = 2f;

	private Vector3 _startPosition;
	private Vector3 _endPosition;
	private float _timer = 0f;
	private bool _goingForward = true;

	private Node3D _playerOnPlatform;

	public override void _Ready()
	{
		_startPosition = GlobalTransform.Origin;
		_endPosition = _startPosition + MoveOffset;
	}

	public override void _PhysicsProcess(double delta)
	{
		// Hitung interpolasi posisi
		_timer += (float)delta;
		float t = _timer / MoveDuration;
		t = Mathf.Clamp(t, 0, 1);

		Vector3 newPosition = _goingForward
			? _startPosition.Lerp(_endPosition, t)
			: _endPosition.Lerp(_startPosition, t);

		Vector3 velocity = (newPosition - GlobalTransform.Origin) / (float)delta;

		GlobalTransform = new Transform3D(GlobalTransform.Basis, newPosition);

		// Kalau ada player di atas, injeksi kecepatan platform
		if (_playerOnPlatform != null && _playerOnPlatform is player p)
		{
			p.SetPlatformVelocity(velocity);
		}

		// Bolak balik
		if (_timer >= MoveDuration)
		{
			_timer = 0;
			_goingForward = !_goingForward;
		}
	}
}

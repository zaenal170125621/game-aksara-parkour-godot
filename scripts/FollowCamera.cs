using Godot;
using System;

public partial class FollowCamera : Node3D
{
	[Export] public Node3D _target;
	[Export] public Vector3 _baseOffset = new Vector3(0, 2, -4);
	[Export] public float ZoomSpeed = 1.0f;
	[Export] public float MinZoom = 2.0f;
	[Export] public float MaxZoom = 8.0f;
	[Export] public float SmoothSpeed = 5.0f;
	[Export] public float OrbitSmoothSpeed = 5.0f;
	[Export] public float OrbitSensitivity = 0.01f;

	private float _currentZoom;
	private float _orbitAngle = 0f;
	private float _targetOrbitAngle = 0f;

	private PhysicsDirectSpaceState3D _spaceState;
	private Vector3 _cameraOffsetCorrected;

	public override void _Ready()
	{
		_currentZoom = _baseOffset.Length();
		_spaceState = GetWorld3D().DirectSpaceState;
		_cameraOffsetCorrected = GlobalPosition;

		// Sembunyikan & kunci cursor
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Process(double delta)
	{
		if (_target == null) return;

		// Scroll zoom (tanpa InputMap)
		if (Input.IsMouseButtonPressed(MouseButton.WheelUp))
			_currentZoom = Mathf.Clamp(_currentZoom - ZoomSpeed, MinZoom, MaxZoom);
		else if (Input.IsMouseButtonPressed(MouseButton.WheelDown))
			_currentZoom = Mathf.Clamp(_currentZoom + ZoomSpeed, MinZoom, MaxZoom);

		// Orbit smoothing
		_orbitAngle = Mathf.LerpAngle(_orbitAngle, _targetOrbitAngle, OrbitSmoothSpeed * (float)delta);

		// Hitung posisi ideal
		Vector3 zoomedOffset = _baseOffset.Normalized() * _currentZoom;
		Vector3 rotatedOffset = zoomedOffset.Rotated(Vector3.Up, _orbitAngle);
		Vector3 desiredPosition = _target.GlobalPosition + rotatedOffset;

		// Raycast anti tembok
		var rayParams = new PhysicsRayQueryParameters3D
		{
			From = _target.GlobalPosition + Vector3.Up * 1.0f,
			To = desiredPosition,
			CollisionMask = 1
		};

		var result = _spaceState.IntersectRay(rayParams);
		if (result.Count > 0)
		{
			Vector3 hitPoint = (Vector3)result["position"];
			Vector3 dir = (desiredPosition - _target.GlobalPosition).Normalized();
			Vector3 correctedPos = hitPoint - dir * 0.2f;
			_cameraOffsetCorrected = _cameraOffsetCorrected.Lerp(correctedPos, SmoothSpeed * (float)delta);
		}
		else
		{
			_cameraOffsetCorrected = _cameraOffsetCorrected.Lerp(desiredPosition, SmoothSpeed * (float)delta);
		}

		GlobalPosition = _cameraOffsetCorrected;
		LookAt(_target.GlobalPosition + Vector3.Up * 1.0f);
	}

	public override void _Input(InputEvent @event)
	{
		// Langsung rotasi saat mouse digerakkan
		if (@event is InputEventMouseMotion motion)
		{
			_targetOrbitAngle -= motion.Relative.X * OrbitSensitivity;
		}
	}
}

using Godot;
using System;

public partial class player : CharacterBody3D
{
	[Export] public float Speed = 3f;
	[Export] public float JumpVelocity = 6f;
	[Export] public float Gravity = 10f;
	[Export] public int MaxJump = 2;
	[Export] public float PushForce = 2f;
	[Export] public float PushDistance = 1.5f;

	private Vector3 velocity = Vector3.Zero;
	private AnimationTree animTree;
	private AnimationNodeStateMachinePlayback animState;

	private Node3D cameraPivot;
	private Vector3 direction = Vector3.Zero;

	private bool isJumping = false;
	private int jumpCount = 0;
	private bool pushing = false;
	private bool isOnLadder = false;

	private AudioStreamPlayer3D walkAudio;
	private AudioStreamPlayer3D jumpAudio;
	private AudioStreamPlayer3D coinAudio;
	private int coins = 0;

	private Vector3 _platformVelocity = Vector3.Zero;

	// === ✅ CHECKPOINT SYSTEM ===
	private Vector3 checkpointPosition;

	[Signal] public delegate void CoinCollectedEventHandler(int coinCount);

	public override void _Ready()
	{
		animTree = GetNode<AnimationTree>("akang/AnimationTree");
		animTree.Active = true;
		animState = (AnimationNodeStateMachinePlayback)animTree.Get("parameters/playback");

		animTree.Set("parameters/Push/time_scale", 2.0f);
		animTree.Set("parameters/Fall/time_scale", 2.0f);
		animTree.Set("parameters/Climb/time_scale", 2.0f);

		cameraPivot = GetTree().Root.GetNode<Node3D>("Main/FollowCamera");

		walkAudio = GetNodeOrNull<AudioStreamPlayer3D>("walkAudio");
		jumpAudio = GetNodeOrNull<AudioStreamPlayer3D>("jumpAudio");
		coinAudio = GetNodeOrNull<AudioStreamPlayer3D>("coinAudio");

		// ✅ Set posisi awal sebagai checkpoint awal
		checkpointPosition = GlobalPosition;
	}

	public void _on_area_3d_body_entered(Node body)
	{
		if (body == this)
		{
			isOnLadder = true;
			Vector3 ladderDir = Vector3.Forward;
			LookAt(GlobalTransform.Origin + ladderDir, Vector3.Up);
		}
	}

	public void _on_area_3d_body_exited(Node body)
	{
		if (body == this)
			isOnLadder = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 input = new Vector3(
			Input.GetAxis("move_left", "move_right"),
			0,
			Input.GetAxis("move_back", "move_forward")
		);

		if (cameraPivot != null)
		{
			Basis camBasis = cameraPivot.GlobalTransform.Basis;
			Vector3 forward = -camBasis.Z;
			Vector3 right = camBasis.X;
			direction = (right * input.X + forward * input.Z).Normalized();
		}
		else
		{
			direction = input;
		}

		// === PUSH SYSTEM ===
		pushing = false;

		if (Input.IsKeyPressed(Key.U) || Input.IsMouseButtonPressed(MouseButton.Left))
		{
			var spaceState = GetWorld3D().DirectSpaceState;
			var query = new PhysicsRayQueryParameters3D
			{
				From = GlobalTransform.Origin,
				To = GlobalTransform.Origin + -GlobalTransform.Basis.Z * PushDistance,
				CollisionMask = 1
			};

			var result = spaceState.IntersectRay(query);
			if (result.Count > 0)
			{
				var obj = result["collider"];
				Node collider = obj.As<Node>();

				if (collider != null && collider.IsInGroup("pushable"))
				{
					pushing = true;
					animState?.Travel("Push");

					if (collider is RigidBody3D box)
					{
						Vector3 pushDir = -GlobalTransform.Basis.Z;
						pushDir.Y = 0;
						pushDir = pushDir.Normalized();
						box.Call("SlideBy", pushDir * PushForce);
					}
				}
				else
				{
					animState?.Travel("Idle");
				}
			}
			else
			{
				animState?.Travel("Idle");
			}
		}

		// === JUMP SYSTEM ===
		if (Input.IsActionJustPressed("ui_accept") && !isOnLadder)
		{
			if (IsOnFloor())
			{
				jumpCount = 1;
				isJumping = true;
				velocity.Y = JumpVelocity;
				animState?.Travel("Jump01");
				jumpAudio?.Play();
			}
			else if (jumpCount == 1)
			{
				jumpCount = 2;
				isJumping = true;
				velocity.Y = JumpVelocity;
				animState?.Travel("Jump01");
				jumpAudio?.Play();
			}
		}

		// === LADDER SYSTEM ===
		if (isOnLadder)
		{
			velocity.Y = 0;

			if (Input.IsActionPressed("move_forward"))
			{
				velocity.Y = Speed;
				animTree.Set("parameters/Climb/time_scale", 2.0f);
				animState?.Travel("Climb");
			}
			else if (Input.IsActionPressed("move_back"))
			{
				velocity.Y = -Speed;
				animTree.Set("parameters/Climb/time_scale", 2.0f);
				animState?.Travel("Climb");
			}
			else
			{
				velocity.Y = 0;
				animTree.Set("parameters/Climb/time_scale", 0.0f);
			}
		}
		else if (IsOnFloor())
		{
			if (!isJumping)
				jumpCount = 0;

			if (!pushing && !Input.IsActionPressed("ui_accept"))
			{
				velocity.Y = 0;

				if (Input.IsKeyPressed(Key.P))
					animState?.Travel("Press");
				else if (Input.IsKeyPressed(Key.Shift))
					animState?.Travel("Roll");
				else if (direction != Vector3.Zero)
					animState?.Travel("Run01");
				else
					animState?.Travel("Idle");
			}
		}
		else
		{
			velocity.Y -= Gravity * (float)delta;

			if (!pushing && velocity.Y < 0)
				animState?.Travel("Fall");
		}

		// Apply platform velocity
		velocity.X = direction.X * Speed + _platformVelocity.X;
		velocity.Z = direction.Z * Speed + _platformVelocity.Z;

		// Walk audio
		if (walkAudio != null && IsOnFloor() && direction.Length() > 0.1f)
		{
			if (!walkAudio.Playing)
				walkAudio.Play();
		}
		else if (walkAudio != null && walkAudio.Playing)
		{
			walkAudio.Stop();
		}

		// Rotation
		if (!isOnLadder && direction.Length() > 0.1f)
		{
			Vector3 lookDir = new Vector3(direction.X, 0, direction.Z);
			Vector3 targetPos = Position + lookDir;

			Vector3 upVector = GetFloorNormal();
			if (upVector == Vector3.Zero)
				upVector = Vector3.Up;

			LookAt(targetPos, upVector);
		}
		else if (isOnLadder)
		{
			Vector3 ladderForward = -GlobalTransform.Basis.Z;
			ladderForward.Y = 0;
			ladderForward = ladderForward.Normalized();
			LookAt(Position + ladderForward, Vector3.Up);
		}

		Velocity = velocity;
		MoveAndSlide();

		_platformVelocity = Vector3.Zero;

		// ✅ Respawn ke checkpoint jika jatuh
		if (GlobalPosition.Y < -10f)
		{
			GlobalPosition = checkpointPosition;
			Velocity = Vector3.Zero;
		}
	}

	public void SetPlatformVelocity(Vector3 platformVelocity)
	{
		_platformVelocity = platformVelocity;
	}

	public void CollectCoin()
	{
		coins += 1;
		EmitSignal(nameof(CoinCollected), coins);
	}

	// ✅ Dipanggil oleh checkpoint saat disentuh
	public void SetCheckpoint(Vector3 position)
	{
		checkpointPosition = position;
		GD.Print("Checkpoint diperbarui ke: ", position);
	}
}

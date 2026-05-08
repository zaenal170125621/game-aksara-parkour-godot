using Godot;
using System;

public partial class pushable : RigidBody3D
{
	public override void _IntegrateForces(PhysicsDirectBodyState3D state)
	{
		// Kunci rotasi agar tidak berputar
		state.AngularVelocity = Vector3.Zero;
	}

	public void SlideBy(Vector3 amount)
	{
		// Geser langsung dengan kecepatan yang ditentukan (kaku dan stabil)
		LinearVelocity = amount;
	}
}

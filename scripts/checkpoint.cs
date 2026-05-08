using Godot;
using System;

public partial class checkpoint : Area3D
{
	public override void _Ready()
	{
		// Menyambungkan event saat body (player) masuk Area3D
		BodyEntered += body_entered;
	}

	private void body_entered(Node3D body)
	{
		// Cek apakah node yang masuk adalah player
		if (body is player p)
		{
			// Perbarui posisi checkpoint pemain
			p.SetCheckpoint(GlobalPosition);

			// Opsional: Tambahkan efek atau log
			GD.Print("Checkpoint tersentuh di posisi: ", GlobalPosition);
		}
	}
}

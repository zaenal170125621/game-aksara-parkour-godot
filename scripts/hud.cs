using Godot;

public partial class hud : CanvasLayer
{
	private Label coinsLabel;

	public override void _Ready()
	{
		coinsLabel = GetNode<Label>("Coins");

		var player = GetTree().Root.GetNode("Main/Player");
		if (player != null)
		{
			player.Connect("CoinCollected", new Callable(this, nameof(OnCoinCollected)));
		}
		else
		{
			GD.PrintErr("Player node not found at Main/Player. Check scene path.");
		}
	}

	private void OnCoinCollected(int coinCount)
	{
		if (coinsLabel != null)
		{
			coinsLabel.Text = coinCount.ToString();
		}
		else
		{
			GD.PrintErr("Coins label not found. Check node path.");
		}
	}
}

extends CanvasLayer

func _on_coin_collected(coins):
	
	$Coins.text = str(coins)


func _on_akang_coin_collected(coinCount: int) -> void:
	pass # Replace with function body.

extends Control

@onready var button = $PanelContainer/MarginContainer/VBoxContainer/ButtonContainer/Cancel

func _ready():
	button.pressed.connect(_on_button_pressed)
	
	if GameManager != null:
		GameManager.PlayerDied.connect(_on_player_died)

		if GameManager.PlayerRuntime != null and GameManager.PlayerRuntime.CurrentHealth <= 0:
			show()

func _exit_tree():
	if GameManager != null and GameManager.PlayerDied.is_connected(_on_player_died):
		GameManager.PlayerDied.disconnect(_on_player_died)

func _on_player_died():
	show()

func _on_button_pressed():
	if GameManager != null:
		GameManager.ResetDungeonRun()
	get_tree().change_scene_to_file("uid://bijs4wx0exdv0")

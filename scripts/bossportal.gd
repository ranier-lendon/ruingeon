extends Area3D

@export var dungeon_complete_ui: Control

func _ready():
	monitoring = false
	hide()
	if GameManager != null:
		GameManager.DungeonComplete.connect(on_dungeon_complete)
	body_entered.connect(on_body_entered)
	body_exited.connect(on_body_exited)

func _exit_tree():
	if GameManager != null and GameManager.DungeonComplete.is_connected(on_dungeon_complete):
		GameManager.DungeonComplete.disconnect(on_dungeon_complete)

func on_dungeon_complete():
	show()
	set_deferred("monitoring", true)

func on_body_entered(body: Node3D):
	if not visible:
		return
	if body.is_in_group("player") and dungeon_complete_ui != null:
		dungeon_complete_ui.visible = true

func on_body_exited(body: Node3D):
	if body.is_in_group("player") and dungeon_complete_ui != null:
		dungeon_complete_ui.visible = false

extends Area3D

@export var target_ui: Control

@onready var interact_label: Label = $"../../MainUI/NpcInteract"

var player_in_range: bool = false


func _on_body_entered(body: Node3D) -> void:
	if body.is_in_group("player"):
		player_in_range = true
		
		if !target_ui.visible:
			interact_label.visible = true


func _on_body_exited(body: Node3D) -> void:
	if body.is_in_group("player"):
		player_in_range = false
		interact_label.visible = false


func _unhandled_input(event: InputEvent) -> void:
	if player_in_range and event.is_action_pressed("interact"):
		target_ui.visible = !target_ui.visible
		interact_label.visible = !target_ui.visible

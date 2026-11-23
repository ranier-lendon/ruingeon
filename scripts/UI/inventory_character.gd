extends Node3D

@onready var animation_player: AnimationPlayer = $AnimationPlayer
var animation_name: String = "UAL1_Standard/Idle"

func _ready() -> void:
	animation_player.play(animation_name)

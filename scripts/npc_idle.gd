extends Node3D

@onready var anim_player: AnimationPlayer = $"../AnimationPlayer"

var idle_anim = "UAL1_Standard/Idle"


func _ready() -> void:
	anim_player.play(idle_anim)

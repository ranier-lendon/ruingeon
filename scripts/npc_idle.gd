extends Node3D

@onready var anim_player: AnimationPlayer = $AnimationPlayer
var idle_anim: StringName = &"UAL1_Standard/Idle"

func _ready() -> void:
	if anim_player == null:
		push_warning("AnimationPlayer not found on %s" % name)
		return
	if anim_player.has_animation(idle_anim):
		anim_player.play(idle_anim)
	else:
		push_warning("Animation '%s' not found in AnimationPlayer" % idle_anim)

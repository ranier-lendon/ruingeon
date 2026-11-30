extends Node3D

@onready var area_3d: Area3D = $Area3D
@onready var portal_ui: Control = $PortalUI

func _ready():
	area_3d.body_entered.connect(_on_body_entered)


func _on_body_entered(body: Node):
	if (body.is_in_group("player")):
		portal_ui.visible = true

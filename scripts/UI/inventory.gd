extends Control

@onready var close_button: Button = $PanelContainer/MarginContainer/VBoxContainer/HBoxContainer/CloseButton


func _ready() -> void:
	close_button.pressed.connect(_on_close_button_pressed)


func _input(event):
	if event.is_action_pressed("inventory"):
		visible = !visible


func _on_close_button_pressed() -> void:
	hide()

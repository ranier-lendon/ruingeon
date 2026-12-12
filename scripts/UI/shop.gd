extends Control

signal item_selected(item_name: String)

@onready var potion_container: VBoxContainer = $PanelContainer/MarginContainer/VBoxContainer/ScrollContainer/VBoxContainer
@onready var filter_all: Button = $PanelContainer/MarginContainer/VBoxContainer/HBoxContainer/Filters/All
@onready var filter_health: Button = $PanelContainer/MarginContainer/VBoxContainer/HBoxContainer/Filters/Health
@onready var filter_speed: Button = $PanelContainer/MarginContainer/VBoxContainer/HBoxContainer/Filters/Speed
@onready var filter_defense: Button = $PanelContainer/MarginContainer/VBoxContainer/HBoxContainer/Filters/Defense
@onready var filter_damage: Button = $PanelContainer/MarginContainer/VBoxContainer/HBoxContainer/Filters/Damage
@onready var close_button: Button = $PanelContainer/MarginContainer/VBoxContainer/HBoxContainer/CloseButton

var filter_buttons: Array[Button] = []

func _ready() -> void:
	filter_buttons = [filter_all, filter_health, filter_speed, filter_defense, filter_damage]

	filter_all.pressed.connect(func(): set_filter("All"))
	filter_health.pressed.connect(func(): set_filter("Health"))
	filter_speed.pressed.connect(func(): set_filter("Speed"))
	filter_defense.pressed.connect(func(): set_filter("Defense"))
	filter_damage.pressed.connect(func(): set_filter("Damage"))

	close_button.pressed.connect(func(): hide())

	# Connect all potion buttons pressed signals
	for child in potion_container.get_children():
		if child is Button:
			child.pressed.connect(func(): _on_potion_pressed(child.name))
	
	set_filter("All")

func _on_potion_pressed(potion_name: String) -> void:
	GameManager.emit_signal("Shop", potion_name)

func set_filter(filter_name: String) -> void:
	for btn in filter_buttons:
		if btn.name == filter_name:
			btn.modulate = Color(1.2, 1.1, 0.8, 1.0)
		else:
			btn.modulate = Color(1.2, 1.1, 0.8, 1.0)
	
	for child in potion_container.get_children():
		if child is Button:
			child.visible = filter_name == "All" or child.is_in_group(filter_name)

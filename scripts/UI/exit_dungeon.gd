extends Button

var path = "uid://bijs4wx0exdv0"

func _ready():
	pressed.connect(on_pressed)
	
func on_pressed():
	var tree = get_tree()
	GameManager.ExitDungeon()
	tree.change_scene_to_file(path)

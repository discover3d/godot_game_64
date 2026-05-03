extends Node

var meshs_shapes

func _ready():
	var file = FileAccess.open("res://godot_character_creator/shapes.dat",FileAccess.READ)
	meshs_shapes = file.get_var()
	file.close()


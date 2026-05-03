extends Node

func _ready():
	var temp =load("res://godot_character_creator/scenes/character_creation_gui.tscn").instantiate()
	add_child(temp)
	temp.set_character(load("res://godot_character_creator/scenes/character_base.tscn").instantiate())

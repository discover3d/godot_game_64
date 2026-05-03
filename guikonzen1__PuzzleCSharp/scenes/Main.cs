using Godot;
using System;

namespace Game;

public partial class Main : Node2D
{

	private Sprite2D cursor;
	private PackedScene buildingScene;
	private Button placeBuildingButton;
	public override void _Ready()
	{
		buildingScene = GD.Load<PackedScene>("res://scenes/buildings/building.tscn");
		cursor = GetNode<Sprite2D>("Sprite2D");
		placeBuildingButton = GetNode<Button>("PlaceBuildingButton");

		cursor.Visible = false;

		placeBuildingButton.Pressed += OnButtonPressed;
		//placeBuildingButton.Connect(Button.SignalName.Pressed, Callable.From(OnButtonPressed)); //Mesma coisa de cima
	}

	private void OnButtonPressed()
	{
		GD.Print("Button Pressed");
		cursor.Visible = true;
	}

	public override void _UnhandledInput(InputEvent _event)
	{
		if (cursor.Visible && _event.IsActionPressed("left_click"))
		{
			PlaceBuildAtMousePosition();
			cursor.Visible = false;
		}
	}

	public override void _Process(double delta)
	{
		cursor.GlobalPosition = GetMouseGridCellPosition() * 64;//Já que mousePosition/64 no (0,1)..(1,1) (valores pequenos)
	}
	private Vector2 GetMouseGridCellPosition()
	{
		var mousePosition = GetGlobalMousePosition();
		var gridPostion = mousePosition / 64;
		return gridPostion.Floor();
	}
	private void PlaceBuildAtMousePosition()
	{
		Node2D build = buildingScene.Instantiate<Node2D>();
		build.GlobalPosition = GetMouseGridCellPosition() * 64;
		AddChild(build);
	}
}

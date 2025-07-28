using Godot;
using System;

public partial class Level1 : Node2D
{
	
	public static Level1 instance;
	[Export] private int defaultLayer;
	[Export] private CanvasLayer[] canvasLayers;


	public override void _Ready()
	{
		instance = this;
		showLayer(defaultLayer);
	}

	public void showLayer(int myInt)
	{
		HideAllLayers();
		canvasLayers[myInt].Show();
	}

	private void HideAllLayers()
	{
		foreach (var layer in canvasLayers)
		{
			layer.Hide();
		}
	}

	public void _on_back_button_button_up()
    {
        MainMenu.instance.showLayer(0);
    }
}

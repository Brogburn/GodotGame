using Godot;
using System;

public partial class AudioMenu : CanvasLayer
{
	 public void _on_back_button_button_up()
    {
        MainMenu.instance.showLayer(0);
    }
}

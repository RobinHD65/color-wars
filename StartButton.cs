using Godot;
using System;

public partial class StartButton : Button
{
    private void OnPressed()
    {
        GetTree().ChangeSceneToFile("res://Main.tscn");
    }
}
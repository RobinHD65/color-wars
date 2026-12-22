using Godot;
using System;

public partial class LeaveButton : Button
{
    private void OnPressed()
    {
        GetTree().Quit();
    }
}
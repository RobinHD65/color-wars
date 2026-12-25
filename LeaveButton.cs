using Godot;


public partial class LeaveButton : Button
{
    private void OnPressed()
    {
        GetTree().Quit();
    }
}
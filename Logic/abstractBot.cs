using Godot;

public abstract class abstractBot
{
    public int lastDepth;
    public double lastEvaluation;
    public abstract Vector2I CalculateMove();
}
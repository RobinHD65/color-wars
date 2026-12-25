using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Godot;

public class NNBot
{
    public double lastEvaluation;
    private Board gameState;
    private NeuralNet neuralNet;

    public NNBot(Board gameState)
    {
        this.gameState = gameState;
        neuralNet = new NeuralNet(gameState.Cells.Length, [200, 200, 200, gameState.Cells.Length]);
        neuralNet.Randomize();
    }

    public NNBot(Board gameState, NeuralNet neuralNet)
    {
        this.gameState = gameState;
        this.neuralNet = neuralNet;
    }

    private double[] encodeGameState()
    {
        double[] vector = new double[2 * gameState.Cells.Length];
        int i = 0;
        foreach (Cell cell in gameState.Cells)
        {
            if (cell.color != Color.None)
            {
                if (cell.color == gameState.ColorToMove) vector[i] = cell.points / 3.0;
                else vector[i + gameState.Cells.Length] = cell.points / 3.0;
            }

            i++;
        }

        return vector;
    }

    public Vector2I CalculateMove()
    {
        List<Vector2I> legalMoves = gameState.GenerateMoves();
        double[] moveScore = neuralNet.output(encodeGameState());
        double maxScore = -1;
        Vector2I bestMove = new Vector2I(-1, -1);
        foreach (Vector2I legalMove in legalMoves)
        {
            int oneDimensionalCoordinate = legalMove.X * gameState.sizeX + legalMove.Y;
            double score = moveScore[oneDimensionalCoordinate];
            if (score > maxScore)
            {
                maxScore = score;
                bestMove = legalMove;
            }
        }

        lastEvaluation = maxScore;
        return bestMove;
    }
}
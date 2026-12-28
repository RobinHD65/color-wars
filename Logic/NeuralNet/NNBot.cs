using System.Collections.Generic;
using Godot;

public class NNBot : abstractBot
{
    private Board gameState;
    private NeuralNet neuralNet;

    public NNBot(Board gameState)
    {
        this.gameState = gameState;
        neuralNet = new NeuralNet(
            2 * gameState.Cells.Length,
            [200, 200, 200, gameState.Cells.Length]
        );
        neuralNet.Randomize(ActivationFunction.ReLU, ActivationFunction.Linear);
    }

    public NNBot(Board gameState, NeuralNet neuralNet)
    {
        this.gameState = gameState;
        this.neuralNet = neuralNet;
    }

    public double[] EncodeGameState(Color sight)
    {
        double[] vector = new double[2 * gameState.Cells.Length];
        int i = 0;
        foreach (Cell cell in gameState.Cells)
        {
            if (cell.color != Color.None)
            {
                if (cell.color == sight) vector[i] = cell.points / 3.0;
                else vector[i + gameState.Cells.Length] = cell.points / 3.0;
            }

            i++;
        }

        return vector;
    }

    public override Vector2I CalculateMove()
    {
        List<Vector2I> legalMoves = gameState.GenerateMoves();
        double[] moveScore = neuralNet.output(EncodeGameState(gameState.ColorToMove));
        double maxScore = double.MinValue;
        Vector2I bestMove = new Vector2I(-1, -1);
        foreach (Vector2I legalMove in legalMoves)
        {
            int oneDimensionalCoordinate = legalMove.X * gameState.sizeY + legalMove.Y;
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
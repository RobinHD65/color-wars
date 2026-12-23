using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Godot;

public class NNBot
{
    public double lastEvaluation;
    private Board GameState;
    private NeuralNet neuralNet;

    public NNBot(Board gameState)
    {
        GameState = gameState;
        neuralNet = new NeuralNet(gameState.Cells.Length, [gameState.Cells.Length, gameState.Cells.Length]);
    }

    /*
     * Konvertiert den aktuellen Spielzustand in ein Vektor,
     * wo leere Felder mit 0,
     * gegnerisch besetzte Felder mit - Anzahl der Punkte
     * und eigene Felder mit + der Anzahl der Punkte, kodiert werden
     */
    private double[] encodeGameState()
    {
        double[] vector = new double[GameState.Cells.Length];
        int i = 0;
        foreach (Cell cell in GameState.Cells)
        {
            if (cell.color != Color.None)
            {
                if (cell.color == GameState.ColorToMove) vector[i] = cell.points;
                else vector[i] = -cell.points;
            }

            i++;
        }

        return vector;
    }

    public Vector2I CalculateMove()
    {
        List<Vector2I> legalMoves = GameState.GenerateMoves();
        double[] moveScore = neuralNet.output(encodeGameState());
        double maxScore = -1;
        Vector2I bestMove = new Vector2I(-1, -1);
        foreach (Vector2I legalMove in legalMoves)
        {
            int oneDimensionalCoordinate = legalMove.X * GameState.sizeX + legalMove.Y;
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
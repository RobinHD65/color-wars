using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;

public partial class minimaxBot
{
    private Board GameState;
    private Stopwatch stopwatch = new Stopwatch();
    private int calcTime;
    public int lastDepth;
    public int lastEvaluation;

    public minimaxBot(Board gameState)
    {
        GameState = gameState;
    }

    // Übergebe hier immer die Farbe des Bots, damit die Perspektive gleich bleibt
    public int Evaluate(Color botColor)
    {
        Color winner = GameState.CheckWin();
        if (winner != Color.None)
        {
            if (winner == botColor) return int.MaxValue;
            else return int.MinValue;
        }

        int eval = 0;
        foreach (Cell cell in GameState.Cells)
        {
            if (cell.color == Color.None) continue;

            if (cell.color == botColor)
            {
                if (cell.points < 3) eval += 10;
                else eval += 30;
            }
            else
            {
                if (cell.points < 3) eval -= 10;
                else eval -= 30;
            }
        }

        return eval;
    }

    private int miniMax(int tiefe, Color botColor, int alpha, int beta)
    {
        Color winner = GameState.CheckWin();
        if (tiefe == 0 || winner != Color.None)
            return Evaluate(botColor);

        List<Vector2I> possibleMoves = GameState.GenerateMoves();
        if (possibleMoves.Count == 0)
            return Evaluate(botColor);

        bool isMaximizing = GameState.ColorToMove == botColor;
        if (isMaximizing) // Bot ist dran, wir wollen den höchsten Score
        {
            int maxScore = int.MinValue;
            foreach (Vector2I move in possibleMoves)
            {
                if (stopwatch.ElapsedMilliseconds >= calcTime) return maxScore;

                if (GameState.MakeMove(move, false))
                {
                    int score = miniMax(tiefe - 1, botColor, alpha, beta);
                    GameState.UnmakeMove();

                    if (score > maxScore)
                    {
                        maxScore = score;
                        if (score > alpha)
                        {
                            alpha = score;
                        }
                    }

                    if (score >= beta)
                    {
                        return score;
                    }
                }
            }

            return maxScore;
        }
        else // Gegner ist dran, wir müssen vom Schlimmsten ausgehen (niedrigster Score) Alpha und Beta sind vertauscht
        {
            int minScore = int.MaxValue / 2;
            foreach (Vector2I move in possibleMoves)
            {
                if (GameState.MakeMove(move, false))
                {
                    int score = miniMax(tiefe - 1, botColor, alpha, beta);
                    GameState.UnmakeMove();
                    if (score < minScore)
                    {
                        minScore = score;
                        if (score < beta)
                        {
                            beta = score;
                        }
                    }

                    if (score <= alpha)
                    {
                        return score;
                    }
                }
            }

            return minScore;
        }
    }

    public Vector2I CalculateMove()
    {
        List<Vector2I> possibleMoves = GameState.GenerateMoves();
        if (possibleMoves.Count == 0) return new Vector2I(-1, -1); // Fallback

        Vector2I calculatedMove = possibleMoves[0];
        // Die Farbe des Bots für diesen ganzen Rechenbaum merken
        Color botColor = GameState.ColorToMove;
        stopwatch.Reset();
        calcTime = 500;
        stopwatch.Start();
        lastDepth = 0;
        //Zeit
        for (int depth = 0; depth < 20; depth++)
        {
            int maxScore = int.MinValue;
            Vector2I bestMoveTD = possibleMoves[0];
            int alpha = int.MinValue;
            int beta = int.MaxValue;
            foreach (Vector2I move in possibleMoves)
            {
                if (stopwatch.ElapsedMilliseconds >= calcTime) return calculatedMove;

                if (GameState.MakeMove(move, false))
                {
                    int score = miniMax(depth, botColor, alpha, beta);
                    GameState.UnmakeMove();

                    if (score > maxScore)
                    {
                        maxScore = score;
                        bestMoveTD = move;
                    }

                    alpha = Math.Max(alpha, maxScore);
                }
            }

            calculatedMove = bestMoveTD;
            lastDepth++;
            lastEvaluation = maxScore;
        }

        return calculatedMove;
    }
}
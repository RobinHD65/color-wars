using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;

public partial class minimaxBot : abstractBot
{
    private Board gameState;
    private Stopwatch stopwatch = new Stopwatch();
    private int calcTime;
    private int maxCalcTime;
    private int maxDepth;

    public minimaxBot(Board gameState, int maxCalcTime, int maxDepth)
    {
        this.gameState = gameState;
        this.maxCalcTime = maxCalcTime;
        this.maxDepth = maxDepth;
    }

    // Übergebe hier immer die Farbe des Bots, damit die Perspektive gleich bleibt
    public int Evaluate(Color botColor)
    {
        Color winner = gameState.CheckWin();
        if (winner != Color.None)
        {
            if (winner == botColor) return int.MaxValue;
            else return int.MinValue;
        }

        int eval = 0;
        foreach (Cell cell in gameState.Cells)
        {
            if (cell.color == Color.None) continue;

            if (cell.color == botColor)
            {
                if (cell.points < 3) eval += 1;
                else eval += 3;
            }
            else
            {
                if (cell.points < 3) eval -= 1;
                else eval -= 3;
            }
        }

        return eval;
    }

    private int miniMax(int tiefe, Color botColor, int alpha, int beta)
    {
        Color winner = gameState.CheckWin();
        if (tiefe == 0 || winner != Color.None)
            return Evaluate(botColor);

        List<Vector2I> possibleMoves = gameState.GenerateMoves();
        if (possibleMoves.Count == 0)
            return Evaluate(botColor);

        bool isMaximizing = gameState.ColorToMove == botColor;
        if (isMaximizing) // Bot ist dran, wir wollen den höchsten Score
        {
            int maxScore = int.MinValue;
            foreach (Vector2I move in possibleMoves)
            {
                if (stopwatch.ElapsedMilliseconds >= calcTime) return maxScore;

                if (gameState.MakeMove(move, false))
                {
                    int score = miniMax(tiefe - 1, botColor, alpha, beta);
                    gameState.UnmakeMove();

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
            int minScore = int.MaxValue;
            foreach (Vector2I move in possibleMoves)
            {
                if (gameState.MakeMove(move, false))
                {
                    int score = miniMax(tiefe - 1, botColor, alpha, beta);
                    gameState.UnmakeMove();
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

    public override Vector2I CalculateMove()
    {
        List<Vector2I> possibleMoves = gameState.GenerateMoves();
        if (possibleMoves.Count == 0) return new Vector2I(-1, -1); // Fallback

        Vector2I calculatedMove = possibleMoves[0];
        // Die Farbe des Bots für diesen ganzen Rechenbaum merken
        Color botColor = gameState.ColorToMove;
        stopwatch.Reset();
        calcTime = maxCalcTime;
        stopwatch.Start();
        lastDepth = 0;
        //Zeit
        for (int depth = 0; depth < maxDepth; depth++)
        {
            int maxScore = int.MinValue;
            Vector2I bestMoveTD = possibleMoves[0];
            int alpha = int.MinValue;
            int beta = int.MaxValue;
            foreach (Vector2I move in possibleMoves)
            {
                if (stopwatch.ElapsedMilliseconds >= calcTime) return calculatedMove;

                if (gameState.MakeMove(move, false))
                {
                    int score = miniMax(depth, botColor, alpha, beta);
                    gameState.UnmakeMove();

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
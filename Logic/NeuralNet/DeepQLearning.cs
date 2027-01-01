using System;
using System.Collections.Generic;
using System.Diagnostics;
using Godot;

public class DeepQLearning
{
    private readonly Random rng = new();

    private Stopwatch stopwatch = new();

    //Hyperparameter
    private double epsilon = 1;
    private double epsilonDecay = 0.9999;
    private double epsilonMin = 0.001;

    private int trainingSteps = 50000;
    private int syncTargetSteps = 500;
    private double learningRate = 0.01;
    private double gamma = 0.95;
    private int batchSize = 16;

    public void Learn(NeuralNet online)
    {
        NeuralNet target = online.Clone();
        List<Experience> replayBuffer = new();
        stopwatch.Start();
        for (int step = 0; step < trainingSteps; step++)
        {
            replayBuffer.AddRange(PlayGame(online));

            List<Experience> batch = Sample(batchSize, replayBuffer);
            if (replayBuffer.Count > 10_000)
            {
                replayBuffer.RemoveRange(
                    0,
                    replayBuffer.Count - 9000
                );
            }

            double batchLoss = 0.0;
            foreach (Experience exp in batch)
            {
                double[] targetVector = target.Output(exp.stateBefore);
                double targetValue = exp.reward;

                if (!exp.done)
                {
                    targetValue -= gamma * ComputeQMax(target, exp.stateAfter); //minus, weil Perspektive wechselt
                }

                double tdError = targetValue - targetVector[exp.action];
                batchLoss += 0.5 * tdError * tdError;

                targetVector[exp.action] = targetValue;
                online.Backpropagate(learningRate, exp.stateBefore, targetVector);
            }

            if (step % syncTargetSteps == 0)
            {
                target = online.Clone();
            }

            epsilon = Math.Max(epsilonMin, epsilon * epsilonDecay);

            if (step % 100 == 0)
            {
                Console.WriteLine($"Schritt {step} fertig! | Loss: {batchLoss:F6}");
                Console.WriteLine("Zeit gebraucht: " + stopwatch.ElapsedMilliseconds + " ms");
                stopwatch.Restart();
            }
        }
    }

    private double ComputeQMax(NeuralNet target, double[] stateAfter)
    {
        double[] qVector = target.Output(stateAfter);
        double max = double.MinValue;
        for (int i = 0; i < stateAfter.Length / 2; i++)
        {
            if (stateAfter[i] != 0) //Checkt nur gültige Züge
            {
                if (qVector[i] > max)
                {
                    max = qVector[i];
                }
            }
        }

        return max;
    }

    private List<Experience> PlayGame(NeuralNet toTrain)
    {
        List<Experience> replayBuffer = new();
        Board game = new();
        game.Start1v1();
        NNBot trainBot = new(game, toTrain);

        while (game.CheckWin() == Color.None)
        {
            PlayMove(trainBot, game, replayBuffer);
        }

        return replayBuffer;
    }

    private void PlayMove(NNBot trainBot, Board game, List<Experience> replayBuffer)
    {
        Color botColor = game.ColorToMove;
        double[] stateBefore = trainBot.EncodeGameState(botColor);
        Vector2I move;
        if (rng.NextDouble() < epsilon)
        {
            move = game.GenerateMoves()[rng.Next(game.GenerateMoves().Count)];
        }
        else
        {
            move = trainBot.CalculateMove();
        }

        int action = move.X * game.sizeY + move.Y;
        game.MakeMove(move, false);
        double[] stateAfter = trainBot.EncodeGameState(game.ColorToMove);
        replayBuffer.Add(
            new Experience(stateBefore, stateAfter, action, Reward(game, botColor),
                game.CheckWin() != Color.None));
    }

    private List<Experience> Sample(int batchSize, List<Experience> buffer)
    {
        List<Experience> batch = new();
        for (int i = 0; i < batchSize; i++)
        {
            int index = Random.Shared.Next(buffer.Count);
            batch.Add(buffer[index]);
        }

        return batch;
    }

    private double Reward(Board game, Color botColor)
    {
        Color result = game.CheckWin();
        if (result != Color.None)
        {
            if (result == botColor)
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }

        return 0;
    }
}


struct Experience
{
    public double[] stateBefore;
    public double[] stateAfter;
    public int action;
    public double reward;
    public bool done;

    public Experience(double[] stateBefore, double[] stateAfter, int action, double reward, bool done)
    {
        this.stateBefore = stateBefore;
        this.stateAfter = stateAfter;
        this.action = action;
        this.reward = reward;
        this.done = done;
    }
}
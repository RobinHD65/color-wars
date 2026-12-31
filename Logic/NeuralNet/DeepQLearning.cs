using System;
using System.Collections.Generic;
using System.Numerics;
using Godot;

public class DeepQLearning
{
    private Random rng = new();

    //Hyperparameter
    private double epsilon = 0.2;

    public void learn(NeuralNet online)
    {
        NeuralNet target = online.Clone();
        List<Experience> replayBuffer = playGame(online);
    }

    private List<Experience> playGame(NeuralNet toTrain)
    {
        List<Experience> replayBuffer = new();
        Board game = new();
        game.Start1v1();
        NNBot trainBot = new(game, toTrain);

        while (game.CheckWin() != Color.None)
        {
            PlayMove(trainBot, game, replayBuffer);
        }

        return replayBuffer;
    }

    private void PlayMove(NNBot trainBot, Board game, List<Experience> replayBuffer)
    {
        Color botColor = game.ColorToMove;
        double[] stateBefore = trainBot.EncodeGameState(botColor);
        Vector2I move = new();
        if (rng.NextDouble() < epsilon)
        {
            move = game.GenerateMoves()[rng.Next(game.GenerateMoves().Count)];
        }
        else
        {
            trainBot.CalculateMove();
        }

        int action = move.X * game.sizeY + move.Y;
        game.MakeMove(move, false);
        double[] stateAfter = trainBot.EncodeGameState(botColor);
        replayBuffer.Add(new Experience(stateBefore, stateAfter, action, Reward(game, botColor)));
    }

    private double Reward(Board game, Color botColor)
    {
        Color result = game.CheckWin();
        if (result != Color.None)
        {
            if (result == botColor)
            {
                return 10000;
            }
            else
            {
                return -10000;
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

    public Experience(double[] stateBefore, double[] stateAfter, int action, double reward)
    {
        this.stateBefore = stateBefore;
        this.stateAfter = stateAfter;
        this.action = action;
        this.reward = reward;
    }
}
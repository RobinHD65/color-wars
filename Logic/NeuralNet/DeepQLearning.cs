using System;
using System.Collections.Generic;
using System.Numerics;
using Godot;

public class DeepQLearning
{
    public void learn(NeuralNet online)
    {
        NeuralNet target = online.Clone();
    }

    private List<Experience> playGame(NeuralNet toTrain, abstractBot enemy)
    {
        List<Experience> replayBuffer = new();
        Board game = new();
        game.Start1v1();
        NNBot trainBot = new(game, toTrain);
        Color botColor;
        int rand = Random.Shared.Next(2);
        if (rand == 0)
        {
            botColor = Color.Red;
            double[] stateBefore = trainBot.EncodeGameState(botColor);
            Vector2I move = trainBot.CalculateMove();
            int action = move.X * game.sizeY + move.Y;
            game.MakeMove(move, false);
        }
        else
        {
            botColor = Color.Blue;
        }

        while (game.CheckWin() != Color.None)
        {
        }

        return replayBuffer;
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
    }
}
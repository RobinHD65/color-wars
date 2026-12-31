using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;

public class EvolutionaryAlgorithm
{
    private List<NeuralNet> population = new();
    private static Random rng = new();
    private Stopwatch stopwatch = new();

    private void InitalizePopulation(int count, int inputLength, int[] layerLength)
    {
        for (int i = 0; i < count; i++)
        {
            population.Add(new NeuralNet(inputLength, layerLength));
            population[i].Randomize(ActivationFunction.ReLU, ActivationFunction.Linear);
        }
    }

    public void learn(int generations, int popSize, int inputLength, int[] layerLength)
    {
        InitalizePopulation(popSize, inputLength, layerLength);
        stopwatch.Start();
        for (int i = 0; i < generations; i++)
        {
            stopwatch.Restart();
            Console.WriteLine("Generation " + (i + 1));
            List<NeuralNet> children = new();
            Console.WriteLine("Mache Paarungsselektion und Crossover");
            for (int j = 0; j < popSize / 2; j++)
            {
                List<NeuralNet> parents = Selection(2, 2);
                children.AddRange(Crossover(parents[0], parents[1]));
            }

            population.AddRange(children);
            Console.WriteLine("Mache Umweltselektion");
            population = Selection((int)Math.Log2(popSize), popSize);

            Console.WriteLine("Berechne bestes Netz der Population");
            NeuralNet bestNeuralNet = CalculateBest();
            Console.WriteLine(fitness(bestNeuralNet));
            bestNeuralNet.Save("neuralNet.json");

            Console.WriteLine("Rechendauer: " + stopwatch.ElapsedMilliseconds + " ms");
        }
    }

    private NeuralNet CalculateBest()
    {
        NeuralNet best = new();
        double bestFitness = double.MinValue;
        foreach (NeuralNet neuralNet in population)
        {
            double netFitness = fitness(neuralNet);
            if (netFitness >= bestFitness)
            {
                best = neuralNet;
                bestFitness = netFitness;
            }
        }

        return best;
    }

    //Turnierselektion
    private List<NeuralNet> Selection(int rounds, int size)
    {
        List<NeuralNet> copy = population.ToList();
        List<NeuralNet> selected = new();
        for (int i = 0; i < size; i++)
        {
            List<NeuralNet> tournament = new();
            int tournamentSize = MyPow(2, rounds);
            if (tournamentSize > copy.Count)
            {
                throw new Exception("Population ist zu klein für diese Turniergröße");
            }

            //Teilnehmer auswählen
            for (int j = 0; j < tournamentSize; j++)
            {
                int index = rng.Next(copy.Count);
                tournament.Add(copy[index]);
                copy.RemoveAt(index);
            }

            tournament = tournament.Shuffle().ToList();

            for (int round = 0; round < rounds; round++)
            {
                int matchCount = tournament.Count / 2;

                NeuralNet[] winners = new NeuralNet[matchCount];
                NeuralNet[] losers = new NeuralNet[matchCount];

                Parallel.For(0, matchCount, match =>
                {
                    // Die beiden Teilnehmer dieses Matches
                    NeuralNet p0 = tournament[match * 2];
                    NeuralNet p1 = tournament[match * 2 + 1];

                    int winner = fitness(p0) > fitness(p1) ? 0 : 1;

                    winners[match] = winner == 0 ? p0 : p1;
                    losers[match] = winner == 0 ? p1 : p0;
                });
                copy.AddRange(losers);
                tournament = winners.ToList();
            }

            if (tournament.Count != 1)
            {
                Console.Error.WriteLine("Mehr als einer übrig geblieben. Es ist was schiefgegangen");
            }

            selected.Add(tournament[0]); //Sollte auch hoffentlich der einzige sein
        }

        return selected;
    }

    private int Match(NeuralNet p0, NeuralNet p1)
    {
        Board game = new Board();
        game.Start1v1();
        NNBot red = new NNBot(game, p0);
        NNBot blue = new NNBot(game, p1);
        while (game.CheckWin() == Color.None)
        {
            if (game.ColorToMove == Color.Red)
            {
                game.MakeMove(red.CalculateMove(), false);
            }
            else if (game.ColorToMove == Color.Blue)
            {
                game.MakeMove(blue.CalculateMove(), false);
            }
        }

        if (game.CheckWin() == Color.Red)
        {
            return 0;
        }
        else
        {
            return 1;
        }
    }

    //uniformes Crossover Perzeptron-weise
    private NeuralNet[] Crossover(NeuralNet parent1, NeuralNet parent2)
    {
        NeuralNet child1 = new NeuralNet(parent1.inputLength, parent1.layerLength);
        NeuralNet child2 = new NeuralNet(parent1.inputLength, parent1.layerLength);
        for (int i = 0; i < parent1.perceptrons.Length; i++)
        {
            for (int j = 0; j < parent1.perceptrons[i].Length; j++)
            {
                if (rng.Next(2) == 0)
                {
                    child1.perceptrons[i][j] = mutate(parent1.perceptrons[i][j].Clone());
                    child2.perceptrons[i][j] = mutate(parent2.perceptrons[i][j].Clone());
                }
                else
                {
                    child1.perceptrons[i][j] = mutate(parent2.perceptrons[i][j].Clone());
                    child2.perceptrons[i][j] = mutate(parent1.perceptrons[i][j].Clone());
                }
            }
        }

        return [child1, child2];
    }

    private Perceptron mutate(Perceptron perceptron)
    {
        const double mutationProbability = 0.01;
        for (int i = 0; i < perceptron.weights.Length; i++)
        {
            if (rng.NextDouble() < mutationProbability)
            {
                perceptron.weights[i] += nextGaussian(0, 0.25);
                perceptron.weights[i] = Math.Clamp(perceptron.weights[i], -2, 2);
            }

            if (rng.NextDouble() < mutationProbability)
            {
                perceptron.bias += nextGaussian(0, 0.25);
                perceptron.bias = Math.Clamp(perceptron.bias, -2, 2);
            }
        }

        return perceptron;
    }

    /*
     * Spielt gegen einen Minimax-Bot in einer Stufe
     */
    private double fitness(NeuralNet neuralNet)
    {
        const int botStrength = 2;
        double fitness = 0.0;

        for (int i = 0; i < 2; i++)
        {
            Board game = new Board();
            game.Start1v1();

            NNBot nnbot = new NNBot(game, neuralNet);
            minimaxBot minimaxBot = new minimaxBot(game, 1000, botStrength);

            bool firstMove = true;
            double lastEval = 0.0;
            int moveCount = 0;
            double sumMoveScore = 0.0;

            if (i == 0) game.MakeMove(nnbot.CalculateMove(), false); // Spiele eine Runde mit Rot und eine Blau

            while (game.CheckWin() == Color.None)
            {
                game.MakeMove(
                    minimaxBot.CalculateMove(), false);

                double currentEval = Math.Clamp(
                    minimaxBot.lastEvaluation, -10000.0, 10000.0);

                if (firstMove)
                {
                    firstMove = false;
                }
                else
                {
                    sumMoveScore += currentEval - lastEval;
                    moveCount++;
                }

                lastEval = currentEval;

                if (minimaxBot.lastDepth != botStrength)
                {
                    Console.WriteLine(
                        "Der Minimax-Bot hat länger als eine Sekunde gebraucht.");
                }

                game.MakeMove(nnbot.CalculateMove(), false);
            }

            if (moveCount > 0)
            {
                fitness -= sumMoveScore / moveCount;
            }
        }

        return fitness / 2.0;
    }

    /*
     * Ab hier ein paar Math-Utility Funktionen, vllt. lagere ich die mal aus
     */
    static int MyPow(int num, int exp)
    {
        int result = 1;
        while (exp > 0)
        {
            if (exp % 2 == 1)
                result *= num;
            exp >>= 1;
            num *= num;
        }

        return result;
    }

    static double nextGaussian(double mean, double stdDev) //Box-Miller-Transformation aus Stack-Overflow
    {
        double u1 = 1.0 - rng.NextDouble(); //uniform(0,1] random doubles
        double u2 = 1.0 - rng.NextDouble();
        double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) *
                               Math.Sin(2.0 * Math.PI * u2); //random normal(0,1)
        return mean + stdDev * randStdNormal;
    }
}
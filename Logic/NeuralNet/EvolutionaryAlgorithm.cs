using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class EvolutionaryAlgorithm
{
    private List<NeuralNet> population = new();
    private static Random rng = new();

    private void InitalizePopulation(int count, int inputLength, int[] layerLength)
    {
        for (int i = 0; i < count; i++)
        {
            population.Add(new NeuralNet(inputLength, layerLength));
            population[i].Randomize();
        }
    }

    public void learn(int generations, int popSize, int inputLength, int[] layerLength)
    {
        InitalizePopulation(popSize, inputLength, layerLength);
        for (int i = 0; i < generations; i++)
        {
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
        }

        Console.WriteLine("Selektiere bestes Neronales Netz");
        Selection((int)Math.Log2(popSize), 1)[0].Save(); //Speichere das beste neronale Netz
    }

    /*
     * Turnierselektion
     * Selection ist so, dass die neuronalen Netze gegeneinander spielen.
     * Und das in K.O. System mit rounds-vielen Runden.
     */
    public List<NeuralNet> Selection(int rounds, int size)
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
                    NeuralNet p1 = tournament[match * 2];
                    NeuralNet p2 = tournament[match * 2 + 1];

                    // 0, wenn der erste verliert; 1, wenn der zweite verliert
                    int loser = Match(p1, p2);

                    losers[match] = loser == 0 ? p1 : p2;
                    winners[match] = loser == 0 ? p2 : p1;
                });
                copy.AddRange(losers);
                tournament = winners.ToList();
            }

            selected.Add(tournament[0]);

            if (tournament.Count != 1)
            {
                Console.Error.WriteLine("Mehr als einer übrig geblieben. Es ist was schiefgegangen");
            }

            selected.Add(tournament[0]); //Sollte auch hoffentlich der einzige sein
        }

        return selected;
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
        const double mutationProbability = 0.001;
        for (int i = 0; i < perceptron.weights.Length; i++)
        {
            if (rng.NextDouble() < mutationProbability)
            {
                perceptron.weights[i] += nextGaussian(0, 0.25);
                perceptron.weights[i] = Math.Clamp(perceptron.weights[i], -2, 2);
            }
        }

        return perceptron;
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

        //Bedenke gebe den Verlierer zurück
        if (game.CheckWin() == Color.Red)
        {
            return 1;
        }
        else
        {
            return 0;
        }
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
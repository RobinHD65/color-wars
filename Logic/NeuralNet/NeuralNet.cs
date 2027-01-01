using System;
using System.Text.Json;
using System.IO;
using System.Text.Json.Serialization;

public class NeuralNet
{
    public int inputLength;
    public int outputLength => perceptrons[^1].Length;
    public int[] layerLength;
    [JsonInclude] public Perceptron[][] perceptrons; // [Layer][Perceptron]

    public static readonly JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true,
        IncludeFields = true
    };

    public NeuralNet()
    {
    }

    public void Backpropagate(double learningRate, double[] input, double[] expectedOutput)
    {
        // Forward Pass
        double[][] inputs = new double[perceptrons.Length + 1][];
        double[][] outputs = new double[perceptrons.Length][];

        inputs[0] = input;

        for (int l = 0; l < perceptrons.Length; l++)
        {
            Perceptron[] layer = perceptrons[l];

            double[] layerOutput = new double[layer.Length];

            for (int i = 0; i < layer.Length; i++)
            {
                layerOutput[i] = layer[i].Output(inputs[l]);
            }

            outputs[l] = layerOutput;
            inputs[l + 1] = layerOutput;
        }

        double[][] delta = new double[perceptrons.Length][];
        //Backpropagation
        for (int l = perceptrons.Length - 1; l >= 0; l--)
        {
            delta[l] = new double[perceptrons[l].Length];
            if (l == perceptrons.Length - 1) //Output-Layer
            {
                for (int p = 0; p < perceptrons[l].Length; p++)
                {
                    switch (perceptrons[l][p].activationFunction)
                    {
                        case ActivationFunction.Linear:
                            delta[l][p] = outputs[l][p] - expectedOutput[p];
                            break;
                        case ActivationFunction.ReLU:
                            if (outputs[l][p] <= 0) delta[l][p] = 0;
                            else delta[l][p] = outputs[l][p] - expectedOutput[p];
                            break;
                        default:
                            Console.Error.WriteLine("Noch nicht implementiert");
                            break;
                    }
                }
            }
            else //Hidden-Layer
            {
                for (int p = 0; p < perceptrons[l].Length; p++)
                {
                    double d = 0.0;

                    switch (perceptrons[l][p].activationFunction)
                    {
                        case ActivationFunction.Linear:
                            for (int k = 0; k < perceptrons[l + 1].Length; k++)
                            {
                                d += perceptrons[l + 1][k].weights[p] * delta[l + 1][k];
                            }

                            break;
                        case ActivationFunction.ReLU:
                            // ReLU-Ableitung berücksichtigen
                            if (outputs[l][p] <= 0)
                            {
                                d = 0;
                            }
                            else
                            {
                                for (int k = 0; k < perceptrons[l + 1].Length; k++)
                                {
                                    d += perceptrons[l + 1][k].weights[p] * delta[l + 1][k];
                                }
                            }

                            break;
                        default:
                            Console.Error.WriteLine("Noch nicht implementiert");
                            break;
                    }

                    delta[l][p] = d;
                }
            }
        }

        //Gewichte ändern
        for (int l = perceptrons.Length - 1; l >= 0; l--)
        {
            for (int p = 0; p < perceptrons[l].Length; p++)
            {
                for (int w = 0; w < perceptrons[l][p].weights.Length; w++)
                {
                    perceptrons[l][p].weights[w] -= learningRate * delta[l][p] * inputs[l][w];
                }

                perceptrons[l][p].bias -= learningRate * delta[l][p];
            }
        }
    }

    public NeuralNet Clone() //erzeugt eine tiefe Kopie
    {
        NeuralNet clone = new();
        clone.inputLength = inputLength;
        clone.layerLength = layerLength.Clone() as int[];
        clone.perceptrons = new Perceptron[layerLength.Length][];
        for (int i = 0; i < layerLength.Length; i++)
        {
            clone.perceptrons[i] = new Perceptron[layerLength[i]];
        }

        for (int i = 0; i < clone.perceptrons.Length; i++)
        {
            for (int j = 0; j < clone.perceptrons[i].Length; j++)
            {
                clone.perceptrons[i][j] = perceptrons[i][j].Clone();
            }
        }

        return clone;
    }


    public NeuralNet(int inputLength, int[] layerLength)
    {
        this.inputLength = inputLength;
        this.layerLength = layerLength.Clone() as int[];
        perceptrons = new Perceptron[layerLength.Length][];
        for (int i = 0; i < layerLength.Length; i++)
        {
            perceptrons[i] = new Perceptron[layerLength[i]];
        }
    }

    public NeuralNet(string file)
    {
        string json = File.ReadAllText(file);
        NeuralNet loaded = JsonSerializer.Deserialize<NeuralNet>(json, options);
        this.inputLength = loaded.inputLength;
        this.layerLength = loaded.layerLength.Clone() as int[];
        this.perceptrons = loaded.perceptrons;
    }

    public double[] Output(double[] input)
    {
        if (input.Length != inputLength)
        {
            throw new ArgumentException($"inputLength is {input.Length} but {inputLength} was expected");
        }

        double[] layerOutput = [];
        foreach (Perceptron[] layer in perceptrons)
        {
            layerOutput = new double[layer.Length];
            for (int i = 0; i < layer.Length; i++)
            {
                layerOutput[i] = layer[i].Output(input);
            }

            input = layerOutput; //das Output des vorherigen Layers ist der input des nächsten Layers
        }

        return layerOutput; //Output NN = Output letztes Layer
    }

    public void Randomize(ActivationFunction hiddenFunction, ActivationFunction outputFunction)
    {
        Random rng = new();
        for (int layer = 0; layer < perceptrons.Length; layer++)
        {
            int inputLength;
            if (layer == 0) inputLength = this.inputLength;
            else inputLength = perceptrons[layer - 1].Length;


            for (int perceptron = 0; perceptron < perceptrons[layer].Length; perceptron++)
            {
                double[] weights = new double[inputLength];
                for (int i = 0; i < weights.Length; i++)
                {
                    weights[i] = rng.NextDouble() * 2.0 - 1.0;
                }

                double randBias = rng.NextDouble() * 2.0 - 1.0;
                bool isOutputLayer = layer + 1 == perceptrons.Length;
                if (isOutputLayer)
                    perceptrons[layer][perceptron] = new Perceptron(weights, randBias, outputFunction);
                else
                    perceptrons[layer][perceptron] = new Perceptron(weights, randBias, hiddenFunction);
            }
        }
    }

    public void KaimingInitialization()
    {
        Random rng = Random.Shared;

        for (int layer = 0; layer < perceptrons.Length; layer++)
        {
            int fanIn = layer == 0
                ? inputLength
                : perceptrons[layer - 1].Length;

            int fanOut = perceptrons[layer].Length;

            bool isOutputLayer = layer + 1 == perceptrons.Length;

            double stdDev;

            if (!isOutputLayer)
            {
                // Kaiming / He Normal für ReLU
                stdDev = Math.Sqrt(2.0 / fanIn);
            }
            else
            {
                // Xavier Normal für Linear
                stdDev = Math.Sqrt(2.0 / (fanIn + fanOut));
            }

            for (int p = 0; p < perceptrons[layer].Length; p++)
            {
                double[] weights = new double[fanIn];

                for (int i = 0; i < weights.Length; i++)
                {
                    weights[i] = MathUtil.NextGaussian(0, stdDev);
                }

                // Bias initial auf 0 setzen
                perceptrons[layer][p] = new Perceptron(
                    weights,
                    0.0,
                    isOutputLayer
                        ? ActivationFunction.Linear
                        : ActivationFunction.ReLU
                );
            }
        }
    }

    public void Print()
    {
        for (int i = 0; i < perceptrons.Length; i++)
        {
            Console.WriteLine("Layer " + i);
            foreach (Perceptron perceptron in perceptrons[i])
            {
                perceptron.Print();
            }
        }
    }

    public void Save(string filename)
    {
        string json = JsonSerializer.Serialize(this, options);
        File.WriteAllText(filename, json);
    }
}
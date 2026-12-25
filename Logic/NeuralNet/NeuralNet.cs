using System;
using System.Text.Json;
using System.IO;
using System.Text.Json.Serialization;

public class NeuralNet
{
    public int inputLength;
    public int outputLength => perceptrons[^1].Length;
    public int[] layerLength;
    [JsonInclude] public Perceptron[][] perceptrons;

    public NeuralNet()
    {
    }

    public static readonly JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true,
        IncludeFields = true
    };

    public NeuralNet(int inputLength, int[] layerLength)
    {
        this.inputLength = inputLength;
        this.layerLength = layerLength.Clone() as int[];
        perceptrons = new Perceptron[layerLength.Length][];
        for (int i = 0; i < layerLength.Length; i++)
        {
            perceptrons[i] = new Perceptron[layerLength[i]];
        }

        Randomize();
    }

    public NeuralNet(double[][][] weights) // [Layer][Perzeptron][Gewichtsnummer]
    {
        inputLength = weights[0][0].Length;
        perceptrons = new Perceptron[weights.Length][];
        for (int i = 0; i < weights.Length; i++)
        {
            perceptrons[i] = new Perceptron[weights[i].Length];
        }

        for (int layer = 0; layer < weights.Length; layer++)
        {
            for (int perceptron = 0; perceptron < weights[layer].Length; perceptron++)
            {
                perceptrons[layer][perceptron] = new Perceptron(weights[layer][perceptron]);
            }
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

    public double[] output(double[] input)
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

    public void Randomize()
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

                perceptrons[layer][perceptron] = new Perceptron(weights, rng.NextDouble() * 2.0 - 1.0);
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

    public void Save()
    {
        string json = JsonSerializer.Serialize(this, options);
        File.WriteAllText("neuralNet.json", json);
    }
}
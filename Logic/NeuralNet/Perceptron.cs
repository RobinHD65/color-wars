using System;

public class Perceptron
{
    public double[] weights;
    public double bias = 1;

    private double Sigmoid(double x)
    {
        return (1 + Math.Tanh(x / 2)) / 2;
    }

    public Perceptron()
    {
    }

    public Perceptron(double[] weights)
    {
        if (weights != null)
        {
            this.weights = weights;
        }
        else
        {
            this.weights = [1];
        }
    }

    public Perceptron(double[] weights, double bias) : this(weights)
    {
        this.bias = bias;
    }

    public double Output(double[] input)
    {
        if (input.Length != weights.Length)
        {
            throw new ArgumentException($"inputLength is {input.Length} but {weights.Length} is expected");
        }

        double sum = bias;
        for (int i = 0; i < input.Length; i++)
        {
            sum += weights[i] * input[i];
        }

        return Sigmoid(sum);
    }

    public void Print()
    {
        Console.Write("[");
        for (int j = 0; j < weights.Length; j++)
        {
            Console.Write(weights[j]);
            if (j != weights.Length - 1) Console.Write("; ");
        }

        Console.Write($"] Bias: {bias}\n");
    }

    public Perceptron Clone()
    {
        return new Perceptron(weights, bias);
    }
}
using System;

public class Perceptron
{
    public double[] weights;
    public double bias = 1;
    public ActivationFunction activationFunction;

    private double Sigmoid(double x)
    {
        return (1 + Math.Tanh(x / 2)) / 2;
    }

    public Perceptron()
    {
    }

    public Perceptron(double[] weights, ActivationFunction activationFunction)
    {
        if (weights != null)
        {
            this.weights = weights.Clone() as double[];
        }
        else
        {
            this.weights = [1];
        }

        this.activationFunction = activationFunction;
    }

    public Perceptron(double[] weights, double bias, ActivationFunction activationFunction) : this(weights,
        activationFunction)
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

        switch (activationFunction)
        {
            case ActivationFunction.Sigmoid:
                return Sigmoid(sum);
            case ActivationFunction.Linear:
                return sum;
            case ActivationFunction.ReLU:
                return Math.Max(0, sum);
            default:
                Console.Error.WriteLine("Warnung keine Aktivierungsfunktion erkannt!");
                return sum;
        }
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
        return new Perceptron(weights, bias, activationFunction);
    }
}

public enum ActivationFunction
{
    Sigmoid,
    Linear,
    ReLU
}
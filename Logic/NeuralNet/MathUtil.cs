using System;

public static class MathUtil
{
    private static Random rng = new();

    public static int MyPow(int num, int exp)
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

    public static double NextGaussian(double mean, double stdDev) //Box-Miller-Transformation aus Stack-Overflow
    {
        double u1 = 1.0 - rng.NextDouble(); //uniform(0,1] random doubles
        double u2 = 1.0 - rng.NextDouble();
        double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) *
                               Math.Sin(2.0 * Math.PI * u2); //random normal(0,1)
        return mean + stdDev * randStdNormal;
    }

    public static void Invert(double[] v)
    {
        for (int i = 0; i < v.Length; i++)
        {
            v[i] = -v[i];
        }
    }
}
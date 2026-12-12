


namespace NeuronPerceptron;

public static class Functions
{
    public static double FSigma(double z)
    {
        return 1 / (1 + Math.Exp(-z));
    }

    public static double[] SoftMax(double[] z)
    {
        double sum = 0;
        for (int i = 0; i < z.Length; i++)
        {
            z[i] = Math.Exp(z[i]);
            sum += z[i];
        }

        for (int i = 0; i < z.Length; i++)
        {
            z[i] = z[i] / sum;
        }

        return z;
    }

    public static double[] LReLU(double[] z, double a)
    {
        for (int i = 0; i < z.Length; i++)
        {
            z[i] = z[i] > 0 ? z[i] : z[i] * a;  /*Math.Max(a * z[i], z[i])*/
        }

        return z;
    }

    /*public static double[] CalculateErrorRange(double[] prediction, byte[] target)
    {
        double[] error = new double[prediction.Length];

        for (int i = 0; i < prediction.Length; i++)
        {
            error[i] = prediction[i] - target[i];
        }

        return error;
    }*/

    /*public static double CrossEntropyLoss(byte rightAnswer) // 1 or 0
    {
        return -Math.Log(rightAnswer);
    }*/
}
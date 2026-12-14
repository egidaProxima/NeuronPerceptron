

using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NeuronPerceptron.Layers;


//public enum Function
//{
//    SoftMax,
//    LeakyReLu
//}

public abstract class MatrixLayer : ILayer
{
    public double[,] Weights { get; set; } = null!;
    public double[] Offsets { get; set; } = null!;

    



    public MatrixLayer()
    {

    }


    public double[] Predict(double[] inputs)
    {
        (int m, int n) = GetMatrixDimension();

        double[] predictions = new double[m];


        for (int neuron = 0; neuron < m; neuron++)
        {
            double prediction = 0;
            for (int weight = 0; weight < n; weight++)
            {
                prediction += Weights[neuron, weight] * inputs[weight];
            }

            predictions[neuron] = prediction + Offsets[neuron];
        }

        return predictions;
    }

    public void Train(double[] inputs, double studySpeed, double[]? errors = null, double[]? rightAnswers = null)
    {
        errors ??= GetErrors(inputs, rightAnswers!);

        (int m, int n) = GetMatrixDimension();


        for (int neuron = 0; neuron < m; neuron++)
        {
            for (int weight = 0; weight < n; weight++)
            {
                Weights[neuron,weight] -= studySpeed * (errors[neuron] * inputs[weight]);
            }

            Offsets[neuron] -= studySpeed * errors[neuron];

        }
    }

    public double[] GetErrors(double[] inputs, double[] rightAnswer)
    {
        (int m, int n) = GetMatrixDimension();


        var neuronsDecision = Predict(inputs);

        var errors = new double[m];
        for (int i = 0; i < m; i++)
        {
            errors[i] = neuronsDecision[i] - rightAnswer[i];
        }

        return errors;
    }

    public double[] GetWeights(int weightIndex)
    {
        (int m, int n) = GetMatrixDimension();


        var weights = new double[m];
        

        for (int neuron = 0; neuron < m; neuron++)
        {
            weights[neuron] = Weights[neuron, weightIndex];
        }

        return weights;
    }

    public (int m, int n) GetMatrixDimension() => (Weights.GetLength(0), Weights.GetLength(1));


}